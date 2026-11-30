using System.Windows;

namespace Ostunimekiri
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // Koduste varude akna avamine
        private void OpenStock_Click(object sender, RoutedEventArgs e)
        {
            StockWindow stockWindow = new StockWindow();
            stockWindow.ShowDialog();
        }

        // Ostunimekirja akna avamine
        private void OpenShopping_Click(object sender, RoutedEventArgs e)
        {
            ShoppingWindow shoppingWindow = new ShoppingWindow();
            shoppingWindow.ShowDialog();
        }
    }
}