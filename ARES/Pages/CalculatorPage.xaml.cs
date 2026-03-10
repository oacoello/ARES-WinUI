using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml;

namespace ARES.Pages
{
    public sealed class CalculatorPage : Page
    {
        public CalculatorPage()
        {
            var grid = new Grid();
            var tb = new TextBlock
            {
                Text = "Calculadora",
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                FontSize = 24
            };
            grid.Children.Add(tb);
            this.Content = grid;
        }
    }
}
