
using System.Globalization;
using System.Net.Sockets;
public class TcpCabinetTransport : ICabinetTransport
{
    public async Task<CommandResult> SetAngleAsync(string id, decimal angle,
    CancellationToken ct)
    {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        cts.CancelAfter(TimeSpan.FromSeconds(1));
        try
        {
            using var client = new TcpClient();
            await client.ConnectAsync("127.0.0.1", 9200, cts.Token);
            using var stream = client.GetStream();
            using var writer = new StreamWriter(stream)
            {
                AutoFlush = true,
                NewLine = "\n"
            };
            using var reader = new StreamReader(stream);
            var text = angle.ToString(CultureInfo.InvariantCulture);
            await writer.WriteLineAsync($"SET {id} {text}");
            var reply = await reader.ReadLineAsync(cts.Token);
            return reply == "OK"
                ? new CommandResult(true, null)
                : new CommandResult(false, reply ?? "no reply");
        }
        catch (Exception ex) when (ex is OperationCanceledException or
SocketException or IOException)
        {
            return new CommandResult(false, ex.Message);
        }
    }
}