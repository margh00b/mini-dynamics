using System.Net.WebSockets;
using System.Text.Json;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<TelemetryStore>();
builder.Services.AddSingleton<ICabinetTransport, TcpCabinetTransport>();
builder.Services.AddSingleton<CabinetCommandService>();
builder.Services.AddHostedService<TelemetryListener>();
builder.Services.AddCors(o => o.AddDefaultPolicy(p =>

p.WithOrigins("http://localhost:4200").AllowAnyHeader().AllowAnyMethod()));
var app = builder.Build();
app.UseCors();
app.UseWebSockets();
app.UseDefaultFiles();
app.UseStaticFiles();


app.MapGet("/cabinets", (TelemetryStore store) => store.Latest);
app.MapGet("/stats", (TelemetryStore store) => new StatsResponse(store.Dropped));
app.MapPut("/cabinets/{id}/angle", async (string id, AngleRequest body, CabinetCommandService service, CancellationToken ct) =>
{
    var outcome = await service.SetAngleAsync(id, body.Angle, ct);
    return outcome switch
    {
        CommandOutcome.Ok => Results.Ok(),
        CommandOutcome.InvalidAngle =>
            Results.BadRequest(new
            {
                error = "Angle must be 0.0 to 10.0 in steps of 0.1"
            }),

        _ => Results.Json(new
        {
            error = "Cabinet did not accept the command"
        }, statusCode: 502)
    };
});
app.Map("/ws/telemetry", async (HttpContext ctx, TelemetryStore store) =>
{
    if (!ctx.WebSockets.IsWebSocketRequest)
    {
        ctx.Response.StatusCode = 400;
        return;
    }
    using var socket = await ctx.WebSockets.AcceptWebSocketAsync();
    var (subscriptionId, reader) = store.Subscribe();
    var json = new JsonSerializerOptions(JsonSerializerDefaults.Web);
    try
    {
        await foreach (var t in reader.ReadAllAsync(ctx.RequestAborted))
        {
            var bytes = JsonSerializer.SerializeToUtf8Bytes(t, json);
            await socket.SendAsync(bytes, WebSocketMessageType.Text, true, ctx.RequestAborted);
        }
    }
    catch (OperationCanceledException) { }
    catch (WebSocketException) { }
    finally
    {
        store.Unsubscribe(subscriptionId);
    }
});
var port = Environment.GetEnvironmentVariable("PORT") ?? "5000";
app.Run($"http://0.0.0.0:{port}");