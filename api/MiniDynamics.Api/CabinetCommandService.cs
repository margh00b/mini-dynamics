public class CabinetCommandService
{
private readonly ICabinetTransport _transport;
public CabinetCommandService(ICabinetTransport transport) => _transport = 
transport;
public async Task<CommandOutcome> SetAngleAsync(string id, decimal angle, 
CancellationToken ct)
{
if (!AngleValidator.IsValid(angle))
return CommandOutcome.InvalidAngle;
var result = await _transport.SetAngleAsync(id, angle, ct);
return result.Success ? CommandOutcome.Ok : 
CommandOutcome.TransportError;
}
}