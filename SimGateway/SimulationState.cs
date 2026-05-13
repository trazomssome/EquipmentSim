namespace SimGateway;

public sealed class SimulationState
{
    private readonly object _lock = new();

    public double X { get; private set; }
    public double Y { get; private set; }
    public double Z { get; private set; }
    public double T { get; private set; }

    public double TargetX { get; private set; }
    public double TargetY { get; private set; }
    public double TargetZ { get; private set; }
    public double TargetT { get; private set; }

    public double SpeedX { get; private set; }
    public double SpeedY { get; private set; }
    public double SpeedZ { get; private set; }
    public double SpeedT { get; private set; }

    public void MoveAxis(string axis, double position, double speed)
    {
        lock (_lock)
        {
            switch (axis.ToUpperInvariant())
            {
                case "X":
                    TargetX = position;
                    SpeedX = speed;
                    break;
                case "Y":
                    TargetY = position;
                    SpeedY = speed;
                    break;
                case "Z":
                    TargetZ = position;
                    SpeedZ = speed;
                    break;
                case "T":
                    TargetT = position;
                    SpeedT = speed;
                    break;
                default:
                    throw new ArgumentException($"Unknown axis: {axis}");
            }
        }
    }

    public Snapshot GetSnapshot()
    {
        lock (_lock)
        {
            return new Snapshot
            {
                X = X,
                Y = Y,
                Z = Z,
                T = T,
                TargetX = TargetX,
                TargetY = TargetY,
                TargetZ = TargetZ,
                TargetT = TargetT,
                SpeedX = SpeedX,
                SpeedY = SpeedY,
                SpeedZ = SpeedZ,
                SpeedT = SpeedT
            };
        }
    }

    public void UpdateCurrentPosition(string axis, double value)
    {
        lock (_lock)
        {
            switch (axis.ToUpperInvariant())
            {
                case "X": X = value; break;
                case "Y": Y = value; break;
                case "Z": Z = value; break;
                case "T": T = value; break;
                default: throw new ArgumentException($"Unknown axis: {axis}");
            }
        }
    }

    public sealed class Snapshot
    {
        public double X { get; init; }
        public double Y { get; init; }
        public double Z { get; init; }
        public double T { get; init; }

        public double TargetX { get; init; }
        public double TargetY { get; init; }
        public double TargetZ { get; init; }
        public double TargetT { get; init; }

        public double SpeedX { get; init; }
        public double SpeedY { get; init; }
        public double SpeedZ { get; init; }
        public double SpeedT { get; init; }
    }
}