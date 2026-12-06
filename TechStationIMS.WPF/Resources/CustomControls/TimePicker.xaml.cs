using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace TechStationIMS.WPF.Resources.CustomControls
{
    public partial class TimePicker : UserControl
    {
        private DispatcherTimer _increaseTimer;
        private DispatcherTimer _decreaseTimer;
        private DateTime _increaseStartTime;
        private DateTime _decreaseStartTime;
        private readonly TimeSpan _accelerationThreshold = TimeSpan.FromSeconds(2);
        private readonly TimeSpan _fastInterval = TimeSpan.FromMilliseconds(20);
        private readonly TimeSpan _normalInterval = TimeSpan.FromMilliseconds(200);

        public static readonly DependencyProperty TimeProperty =
            DependencyProperty.Register(nameof(Time), typeof(string), typeof(TimePicker),
                new PropertyMetadata("12:00", OnTimeChanged));

        public string Time
        {
            get => (string)GetValue(TimeProperty);
            set => SetValue(TimeProperty, value);
        }

        public TimePicker()
        {
            InitializeComponent();
            TimeTextBox.Text = Time;
            TimeTextBox.TextChanged += TimeTextBox_TextChanged;
            TimeTextBox.CaretIndex = 0;

            _increaseTimer = new DispatcherTimer { Interval = _normalInterval };
            _increaseTimer.Tick += IncreaseTimeTick;

            _decreaseTimer = new DispatcherTimer { Interval = _normalInterval };
            _decreaseTimer.Tick += DecreaseTimeTick;
        }

        private void TimePicker_Loaded(object sender, RoutedEventArgs e)
        {
            TimeTextBox.Text = Time;
            TimeTextBox.TextChanged += TimeTextBox_TextChanged;
        }

        private void OnPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            TextBox textBox = sender as TextBox;
            if (textBox == null) return;

            if (!char.IsDigit(e.Text[0]))
            {
                e.Handled = true;
                return;
            }

            int cursorPosition = textBox.CaretIndex;
            string currentText = textBox.Text.Replace(":", "");

            if (cursorPosition == 2)
            {
                cursorPosition++;
            }

            char[] timeChars = currentText.ToCharArray();

            if (cursorPosition < 5)
            {
                int index = cursorPosition < 3 ? cursorPosition : cursorPosition - 1;
                timeChars[index] = e.Text[0];
            }

            int hours = int.Parse(timeChars[0].ToString() + timeChars[1].ToString());
            int minutes = int.Parse(timeChars[2].ToString() + timeChars[3].ToString());

            hours = Math.Min(hours, 23);
            minutes = Math.Min(minutes, 59);

            textBox.Text = $"{hours:00}:{minutes:00}";

            cursorPosition++;
            if (cursorPosition == 2) cursorPosition++;

            textBox.CaretIndex = Math.Min(cursorPosition, textBox.Text.Length);

            e.Handled = true;
        }

        private void IncreaseTime(object sender, System.Windows.RoutedEventArgs e)
        {
            AdjustMinutes(1);
        }

        private void DecreaseTime(object sender, System.Windows.RoutedEventArgs e)
        {
            AdjustMinutes(-1);
        }

        private void AdjustMinutes(int delta)
        {
            string[] parts = TimeTextBox.Text.Split(':');
            if (parts.Length != 2) return;

            int hours = int.Parse(parts[0]);
            int minutes = int.Parse(parts[1]);

            minutes += delta;
            if (minutes >= 60)
            {
                minutes = 0;
                hours = (hours + 1) % 24;
            }
            else if (minutes < 0)
            {
                minutes = 59;
                hours = (hours - 1 + 24) % 24;
            }

            TimeTextBox.Text = $"{hours:00}:{minutes:00}";
        }

        private void IncreaseTime_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            _increaseStartTime = DateTime.Now;
            _increaseTimer.Interval = _normalInterval;
            _increaseTimer.Start();
        }

        private void IncreaseTime_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            _increaseTimer.Stop();
        }

        private void DecreaseTime_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            _decreaseStartTime = DateTime.Now;
            _decreaseTimer.Interval = _normalInterval;
            _decreaseTimer.Start();
        }

        private void DecreaseTime_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            _decreaseTimer.Stop();
        }

        private void IncreaseTimeTick(object sender, EventArgs e)
        {
            if (DateTime.Now - _increaseStartTime >= _accelerationThreshold)
            {
                _increaseTimer.Interval = _fastInterval;
            }
            AdjustMinutes(1);
        }

        private void DecreaseTimeTick(object sender, EventArgs e)
        {
            if (DateTime.Now - _decreaseStartTime >= _accelerationThreshold)
            {
                _decreaseTimer.Interval = _fastInterval;
            }
            AdjustMinutes(-1);
        }

        private static void OnTimeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is TimePicker timePicker)
            {
                timePicker.TimeTextBox.Text = (string)e.NewValue;
            }
        }

        private void TimeTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            Time = TimeTextBox.Text;
        }
    }
}
