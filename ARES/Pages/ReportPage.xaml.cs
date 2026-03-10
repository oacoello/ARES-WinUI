using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml;

namespace ARES.Pages
{
    public sealed class ReportPage : Page
    {
        public ReportPage()
        {
            var grid = new Grid();
            var tb = new TextBlock
            {
                Text = "Reporte",
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                FontSize = 24
            };
            grid.Children.Add(tb);
            this.Content = grid;
        }
    }
}
