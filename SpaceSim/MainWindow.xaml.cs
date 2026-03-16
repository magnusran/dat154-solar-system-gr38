using System.Globalization;
using System.Numerics;
using System.Reflection.Metadata;
using System.Text;
using System.Text.RegularExpressions;
using System.Timers;
using System.Windows;
using System.Windows.Automation.Text;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SpaceSim
{
    class SystemManager
    {
        private System.Timers.Timer _timer;
        public event Action DoTick;

        public void StartSim()
        {
            _timer = new System.Timers.Timer(200);
            _timer.Elapsed += onTimer;
        }

        private void onTimer(Object source, ElapsedEventArgs e)
        {
            DoTick?.Invoke();
        }

        public void StopSim()
        {
            _timer.Dispose(); 
        }
    }

    public partial class MainWindow : Window
    {
        private DrawingHost _host;
        private List<SpaceObject> _solarSystem;
        private List<Brush> _brushes;
        private SpaceObject _focusedSpaceObj;
        private float _time = 0f;
        private bool _showLabels = true;
        private bool _showOrbits = true;
        private float _zoom = 0.00005f;
        private float _speed = 1f;

        public MainWindow()
        {
            SpaceObject sun = new("Sun", null, 0, 0f) { Color = System.Drawing.Color.Yellow };
            
            SpaceObject mercury = new("Mercury", sun, 57910, 87.97f) { Color = System.Drawing.Color.Gray };
            SpaceObject venus = new("Venus", sun, 108200, 224.7f) { Color = System.Drawing.Color.Orange };
            SpaceObject earth = new("Earth", sun, 149600, 365.26f) { Color = System.Drawing.Color.DeepSkyBlue };
            SpaceObject mars = new("Mars", sun, 227940, 686.98f) { Color = System.Drawing.Color.Red };
            SpaceObject jupiter = new("Jupiter", sun, 778330, 4332.71f) { Color = System.Drawing.Color.Brown };
            SpaceObject saturn = new("Saturn", sun, 1429400, 10759.5f) { Color = System.Drawing.Color.Gold };
            SpaceObject uranus = new("Uranus", sun, 2870990, 30685f) { Color = System.Drawing.Color.LightBlue };
            SpaceObject neptune = new("Neptune", sun, 4504300, 60190f) { Color = System.Drawing.Color.Blue };
            SpaceObject pluto = new("Pluto", sun, 5913520, 90550f) { Color = System.Drawing.Color.LightGray };

            _solarSystem = [
              sun,
              mercury,
              venus,
              earth,
              mars,
              jupiter,
              saturn,
              uranus,
              neptune,
              pluto,
            ];
            _focusedSpaceObj = _solarSystem.First();

            _brushes = [];

            foreach (var obj in _solarSystem)
            {
                _brushes.Add(new SolidColorBrush(ConvertColor(obj.Color)));
            }

            InitializeComponent();

            _host = new DrawingHost();
            MainCanvas.Children.Add(_host);

            CompositionTarget.Rendering += OnUpdate;
        }

        private void OnUpdate(object sender, EventArgs e)
        {
            _time += _speed;
            DrawingContext dc = _host.Visual.RenderOpen();

            dc.DrawRectangle(Brushes.Black, null, new Rect(0, 0, ActualWidth, ActualHeight));


            Vector2 focusWorldPos = _focusedSpaceObj.OrbitPeriod == 0
                ? Vector2.Zero
                : _focusedSpaceObj.CalculatePosition(_time / _focusedSpaceObj.OrbitPeriod);

            double offsetX = (ActualWidth / 2) - (focusWorldPos.X * _zoom);
            double offsetY = (ActualHeight / 2) - (focusWorldPos.Y * _zoom);

            dc.PushTransform(new TranslateTransform(offsetX, offsetY));

            for (int i = 0; i < _solarSystem.Count; i++)
            {
                SpaceObject obj = _solarSystem[i];

                Vector2 pos = obj.OrbitPeriod == 0
                    ? Vector2.Zero
                    : obj.CalculatePosition(_time / obj.OrbitPeriod);

                Point drawPos = new Point(pos.X * _zoom, pos.Y * _zoom);

                if (_showOrbits && obj.OrbitRadius > 0)
                {
                    dc.DrawEllipse(null, new Pen(Brushes.White, 0.5), new Point(0, 0), obj.OrbitRadius * _zoom, obj.OrbitRadius * _zoom);
                }

                dc.DrawEllipse(_brushes[i], null, drawPos, 10, 10);

                if (_showLabels)
                {
                    dc.DrawText(new FormattedText(obj.Name, CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
                        new Typeface("Arial"), 12, Brushes.White, 1),
                        new Point(drawPos.X + 12, drawPos.Y - 6));
                }
            }

            dc.Pop();
            dc.Close();
        }
        private void PlanetComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _focusedSpaceObj = _solarSystem[PlanetComboBox.SelectedIndex];
        }

        private void LabelsCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            _showLabels = true;
        }

        private void LabelsCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            _showLabels = false;
        }

        private void Canvas_MouseWheel(object sender, MouseWheelEventArgs e)
        {
            float zoomFactor = 1.1f;

            if (e.Delta > 0)
                _zoom *= zoomFactor;
            else
                _zoom /= zoomFactor;
        }

        public static System.Windows.Media.Color ConvertColor(System.Drawing.Color color)
        {
            return System.Windows.Media.Color.FromArgb(color.A, color.R, color.G, color.B);
        }

        private void OrbitsCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            _showOrbits = true;
        }

        private void OrbitsCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            _showOrbits = false;
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            float delta = 0f;
            switch (e.Key)
            {
                case Key.Left:
                    delta = -0.1f;
                    break;
                case Key.Right:
                    delta = 0.1f;
                    break;
            }

            _speed = MathF.Max(0.1f, _speed + delta);
        }
    }

    public class DrawingHost : FrameworkElement
    {
        public DrawingVisual Visual { get; } = new DrawingVisual();

        public DrawingHost() => AddVisualChild(Visual);

        protected override int VisualChildrenCount => 1;
        protected override Visual GetVisualChild(int index) => Visual;
    }
}