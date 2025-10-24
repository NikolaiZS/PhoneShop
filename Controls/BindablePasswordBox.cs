using System.Windows;
using System.Windows.Controls;

namespace PhoneShop.Controls
{
    public class BindablePasswordBox : TextBox
    {
        private bool _isUpdating;

        public static readonly DependencyProperty PasswordProperty =
            DependencyProperty.Register(
                "Password",
                typeof(string),
                typeof(BindablePasswordBox),
                new FrameworkPropertyMetadata(
                    string.Empty,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    OnPasswordPropertyChanged));

        public string Password
        {
            get => (string)GetValue(PasswordProperty);
            set => SetValue(PasswordProperty, value);
        }

        public static readonly DependencyProperty WatermarkProperty =
            DependencyProperty.Register(
                "Watermark",
                typeof(string),
                typeof(BindablePasswordBox));

        public string Watermark
        {
            get => (string)GetValue(WatermarkProperty);
            set => SetValue(WatermarkProperty, value);
        }

        public BindablePasswordBox()
        {
            this.TextChanged += (sender, args) =>
            {
                if (_isUpdating) return;

                Password = new string('●', Text.Length);
                _isUpdating = true;
                CaretIndex = Text.Length;
                _isUpdating = false;
            };
        }

        private static void OnPasswordPropertyChanged(
            DependencyObject d,
            DependencyPropertyChangedEventArgs e)
        {
            var box = (BindablePasswordBox)d;
            if (box._isUpdating) return;

            box._isUpdating = true;
            box.Text = new string('●', box.Password?.Length ?? 0);
            box._isUpdating = false;
        }
    }
}