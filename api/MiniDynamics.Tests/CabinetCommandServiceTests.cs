using NSubstitute;
using Xunit;
public class CabinetCommandServiceTests
{
[Fact]
public async Task InvalidAngle_IsRejected_AndTransportIsNeverCalled()
{
var transport = Substitute.For<ICabinetTransport>();
var service = new CabinetCommandService(transport);
var outcome = await service.SetAngleAsync("cab1", 99m, 
CancellationToken.None);
Assert.Equal(CommandOutcome.InvalidAngle, outcome);
_ = transport.DidNotReceiveWithAnyArgs().SetAngleAsync(default!, 
default, default);
}
[Fact]
public async Task ValidAngle_CallsTransport_AndReturnsOk()
{
var transport = Substitute.For<ICabinetTransport>();
transport.SetAngleAsync(default!, default, default)
.ReturnsForAnyArgs(new CommandResult(true, null));
var service = new CabinetCommandService(transport);
var outcome = await service.SetAngleAsync("cab1", 4.5m, 
CancellationToken.None);
Assert.Equal(CommandOutcome.Ok, outcome);
_ = transport.Received(1).SetAngleAsync("cab1", 4.5m, 
Arg.Any<CancellationToken>());
}

[Fact]
public async Task TransportFailure_ReturnsTransportError()
{
var transport = Substitute.For<ICabinetTransport>();
transport.SetAngleAsync(default!, default, default)
.ReturnsForAnyArgs(new CommandResult(false, "timeout"));
var service = new CabinetCommandService(transport);
var outcome = await service.SetAngleAsync("cab1", 4.5m, 
CancellationToken.None);
Assert.Equal(CommandOutcome.TransportError, outcome);
}
}