using System;
using System.Collections.Generic;
using System.Text;

namespace MotionControlApp.Axis.Interface
{
    public interface IAxis
    {
        string Name { get; }
        AxisState State { get; }
        AxisType Type { get; }

        Task MoveAsync(double position, double speed, CancellationToken cancellationToken = default);
        Task StopAsync();
        Task HomeAsync(CancellationToken cancellationToken = default);
        Task RefreshStateAsync();
    }

    public sealed class AxisState
    {
        public double CurrentPosition { get; set; }
        public double TargetPosition { get; set; }
        public double Speed { get; set; }

        public bool IsBusy { get; set; }
        public bool IsServoOn { get; set; }
        public bool HasAlarm { get; set; }
    }
}
