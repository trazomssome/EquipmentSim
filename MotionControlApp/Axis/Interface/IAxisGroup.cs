using System;
using System.Collections.Generic;
using System.Text;

namespace MotionControlApp.Axis.Interface
{
    public interface IAxisGroup
    {
        string Name { get; }
        IReadOnlyList<IAxis> All { get; }
        Task MoveAsync(List<double> positions, List<double> speeds, CancellationToken cancellationToken = default);
        Task StopAsync();
        Task StopAsync(List<AxisType> axes);
        Task HomeAsync(CancellationToken cancellationToken = default);
        Task HomeAsync(List<AxisType> axes, CancellationToken cancellationToken = default);
        Task RefreshStateAsync();
    }
}
