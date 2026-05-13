using MotionControlApp.Axis.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace MotionControlApp.Axis
{
    internal class AxisGroup : IAxisGroup
    {
        public IReadOnlyList<IAxis> All { get; init; }

        public AxisGroup(List<IAxis> axes)
        {
            All = axes;
        }

        public Task MoveAsync(List<double> positions, List<double> speeds, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task StopAsync()
        {
            throw new NotImplementedException();
        }

        public Task StopAsync(List<AxisType> axes)
        {
            throw new NotImplementedException();
        }

        public Task HomeAsync(CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task HomeAsync(List<AxisType> axes, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task RefreshStateAsync()
        {
            throw new NotImplementedException();
        }
    }
}
