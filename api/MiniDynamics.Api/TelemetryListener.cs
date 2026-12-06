using System.Net.Sockets;
using System.Text;
public class TelemetryListener : BackgroundService
{
    private readonly TelemetryStore _store;
    private readonly ILogger<TelemetryListener> _log;
    public TelemetryListener(TelemetryStore store, ILogger<TelemetryListener> log)
    {
        _store = store;
        _log = log;
    }
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var udp = new UdpClient(9100);
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var packet = await udp.ReceiveAsync(stoppingToken);
                var text = Encoding.UTF8.GetString(packet.Buffer);
                if (TelemetryParser.TryParse(text, out var telemetry))
                    _store.Publish(telemetry!);
                else
                    _log.LogWarning("Ignoring malformed packet: {Text}",
text);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }
}