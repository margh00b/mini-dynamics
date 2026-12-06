using System.Collections.Concurrent;
using System.Threading.Channels;
public class TelemetryStore
{
    private readonly ConcurrentDictionary<string, Telemetry> _latest = new();
    private readonly ConcurrentDictionary<Guid, Channel<Telemetry>> _subscribers = new();
    private long _dropped;
    public IReadOnlyList<Telemetry> Latest => _latest.Values.OrderBy(t => t.Id).ToList();
    public long Dropped => Interlocked.Read(ref _dropped);
    public void Publish(Telemetry t)
    {

        if (_latest.TryGetValue(t.Id, out var prev) && t.Seq > prev.Seq + 1)
            Interlocked.Add(ref _dropped, t.Seq - prev.Seq - 1);
        _latest[t.Id] = t;
        foreach (var channel in _subscribers.Values)
            channel.Writer.TryWrite(t);
    }
    public (Guid Id, ChannelReader<Telemetry> Reader) Subscribe()
    {
        var channel = Channel.CreateBounded<Telemetry>(
            new BoundedChannelOptions(100)
            {
                FullMode = BoundedChannelFullMode.DropOldest
            });
        var id = Guid.NewGuid();
        _subscribers[id] = channel;
        return (id, channel.Reader);
    }
    public void Unsubscribe(Guid id) => _subscribers.TryRemove(id, out _);
}