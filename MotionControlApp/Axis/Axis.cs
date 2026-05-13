using MotionControlApp.Axis.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace MotionControlApp.Axis
{
    internal class Axis : IAxis
    {
        public Axis(string name, AxisType type)
        {
            Name = name;
            Type = type;
        }

        public string Name { get; init; }

        public AxisState State { get; init; } = new AxisState();

        public AxisType Type { get; init; }

        public Task HomeAsync(CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task MoveAsync(double position, double speed, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task RefreshStateAsync()
        {
            throw new NotImplementedException();
        }

        public Task StopAsync()
        {
            throw new NotImplementedException();
        }
    }
}
