using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace ARES.Pages
{
    public sealed class SettingsPage : Page
    {
        private RadioButton rbSystem;
        private RadioButton rbLight;
        private RadioButton rbDark;

        public SettingsPage()
        {
            var main = new StackPanel { Spacing = 12, Margin = new Thickness(20) };

            main.Children.Add(new TextBlock { Text = "Settings", FontSize = 20 });
            main.Children.Add(new TextBlock { Text = "Theme", FontWeight = Microsoft.UI.Text.FontWeights.SemiBold });

            rbSystem = new RadioButton { Content = "System" };
            rbLight = new RadioButton { Content = "Light" };
            rbDark = new RadioButton { Content = "Dark" };

            rbSystem.Checked += ThemeRadio_Checked;
            rbLight.Checked += ThemeRadio_Checked;
            rbDark.Checked += ThemeRadio_Checked;

            var stack = new StackPanel { Orientation = Orientation.Vertical, Spacing = 8 };
            stack.Children.Add(rbSystem);
            stack.Children.Add(rbLight);
            stack.Children.Add(rbDark);

            main.Children.Add(stack);

            this.Content = main;

            InitializeThemeSelection();
        }

        private void InitializeThemeSelection()
        {
            var mainWindow = MainWindow.Current;
            if (mainWindow?.Content is FrameworkElement fe)
            {
                switch (fe.RequestedTheme)
                {
                    case ElementTheme.Dark:
                        rbDark.IsChecked = true;
                        break;
                    case ElementTheme.Light:
                        rbLight.IsChecked = true;
                        break;
                    default:
                        rbSystem.IsChecked = true;
                        break;
                }
            }
        }

        private void ThemeRadio_Checked(object sender, RoutedEventArgs e)
        {
            var mainWindow = MainWindow.Current;
            if (mainWindow == null)
                return;

            if (rbDark.IsChecked == true)
            {
                mainWindow.SetTheme(ElementTheme.Dark);
            }
            else if (rbLight.IsChecked == true)
            {
                mainWindow.SetTheme(ElementTheme.Light);
            }
            else
            {
                mainWindow.SetTheme(ElementTheme.Default);
            }
        }
    }
}
