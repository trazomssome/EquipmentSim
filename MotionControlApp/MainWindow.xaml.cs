using EquipmentSim.Grpc;
using Grpc.Net.Client;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MotionControlApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly SimulatorControl.SimulatorControlClient _client;

        public MainWindow()
        {
            InitializeComponent();

            var channel = GrpcChannel.ForAddress("http://localhost:5055");
            _client = new SimulatorControl.SimulatorControlClient(channel);
        }
        private async Task MoveXAsync(double position)
        {
            var reply = await _client.MoveAxisAsync(new MoveAxisRequest
            {
                Axis = "X",
                Position = position,
                Speed = 2.0
            });

            StatusText.Text = $"{reply.Ok} / {reply.Message}";
        }

        private async void MoveX0_Click(object sender, RoutedEventArgs e) => await MoveXAsync(0);
        private async void MoveX3_Click(object sender, RoutedEventArgs e) => await MoveXAsync(3);
        private async void MoveX6_Click(object sender, RoutedEventArgs e) => await MoveXAsync(6);

        private async void ReadState_Click(object sender, RoutedEventArgs e)
        {
            var state = await _client.GetStateAsync(new GetStateRequest());
            StatusText.Text = $"CurrentX={state.X:0.00}, TargetX={state.TargetX:0.00}";
        }
    }
}