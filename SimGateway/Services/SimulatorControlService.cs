using EquipmentSim.Grpc;
using Grpc.Core;

namespace SimGateway.Services;

public sealed class SimulatorControlService : SimulatorControl.SimulatorControlBase
{
    private readonly SimulationState _state;

    public SimulatorControlService(SimulationState state)
    {
        _state = state;
    }

    public override Task<CommandReply> MoveAxis(MoveAxisRequest request, ServerCallContext context)
    {
        try
        {
            _state.MoveAxis(request.Axis, request.Position, request.Speed);

            return Task.FromResult(new CommandReply
            {
                Ok = true,
                Message = $"Accepted {request.Axis} -> {request.Position}"
            });
        }
        catch (Exception ex)
        {
            return Task.FromResult(new CommandReply
            {
                Ok = false,
                Message = ex.Message
            });
        }
    }

    public override Task<SimulatorStateReply> GetState(GetStateRequest request, ServerCallContext context)
    {
        var s = _state.GetSnapshot();

        return Task.FromResult(new SimulatorStateReply
        {
            X = s.X,
            Y = s.Y,
            Z = s.Z,
            T = s.T,
            TargetX = s.TargetX,
            TargetY = s.TargetY,
            TargetZ = s.TargetZ,
            TargetT = s.TargetT,
            SpeedX = s.SpeedX,
            SpeedY = s.SpeedY,
            SpeedZ = s.SpeedZ,
            SpeedT = s.SpeedT
        });
    }
}