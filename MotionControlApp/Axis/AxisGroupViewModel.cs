using MotionControlApp.Axis.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace MotionControlApp.Axis
{
    public class AxisGroupViewModel
    {
        private readonly IAxisGroup _axisGroup;

        public AxisGroupViewModel(IAxisGroup axis)
        {
            _axisGroup = axis;
        }

        public string Name => _axisGroup.Name;

        public async Task MoveAsync(List<double> positions, List<double> speeds)
        {
            await _axisGroup.MoveAsync(positions, speeds);
        }

        public async Task StopAsync()
        {
            await _axisGroup.StopAsync();
        }

        public async Task RefreshAsync()
        {
            await _axisGroup.RefreshStateAsync();
        }
    }
}
