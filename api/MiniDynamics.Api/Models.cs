public record Telemetry(string Id, double Angle, double Temp, long Seq);
public record CommandResult(bool Success, string? Error);
public enum CommandOutcome { Ok, InvalidAngle, TransportError }

public interface ICabinetTransport
{
    Task<CommandResult> SetAngleAsync(string id, decimal angle,
    CancellationToken ct);
}
public record AngleRequest(decimal Angle);
public record StatsResponse(long Dropped);