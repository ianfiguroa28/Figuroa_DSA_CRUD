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

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public List<Product> Products { get; set; }
        public List<ShoppingCart> Cart { get; set; }

        public MainWindow()
        {
            InitializeComponent();

            InitializeData();

            DataContext = this;
        }

        private void InitializeData()
        {
            LoadProducts();
            LoadShoppingCart();
        }

        private void LoadProducts()

        {
            Products = new List<Product>
            {
                new Product
                {
                    ID = "1",
                    ItemName = "Laptop",
                    Description = "A high-performance laptop",
                    Price = "10000"
                },
                new Product
                {
                    ID = "2",
                    ItemName = "Smartphone",
                    Description = "A pink smartphone",
                    Price = "10000"
                }
            };

        }
        private void LoadShoppingCart()
        {
            Cart = new List<ShoppingCart>
            {
                new ShoppingCart
                {
                    ID = "1",
                    ItemName = "Laptop",
                    Description = "A high-performance laptop",
                    Price = "10000"

                },

                new ShoppingCart
                {
                    ID = "2",
                    ItemName = "Smartphone",
                    Description = "A pink smartphone",
                    Price = "10000"
                }
            };

        }

        public class Product
        {
            public required string ID { get; set; }
            public required string ItemName { get; set; }

            public required string Description { get; set; }

            public required string Price { get; set; }

        }

        public class ShoppingCart
        {
            public required string ID { get; set; }

            public required string ItemName { get; set; }

            public required string Description { get; set; }

            public required string Price { get; set; }

        }
    }
}