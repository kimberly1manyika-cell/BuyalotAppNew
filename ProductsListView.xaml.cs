using Microsoft.Maui.Controls;
using System.Collections.ObjectModel;

namespace BuyalotAppNew
{
    public partial class ProductsListView : ContentPage
    {
        public ObservableCollection<Product> Products { get; set; }

        public ProductsListView()
        {
            InitializeComponent();
            LoadProducts();
            ProductsCollection.ItemsSource = Products;
        }

        private void LoadProducts()
        {
            Products = new ObservableCollection<Product>
            {
                new Product { Name = "Wireless Headphones", Price = "$99.99" },
                new Product { Name = "Smart Watch", Price = "$199.99" },
                new Product { Name = "Bluetooth Speaker", Price = "$59.99" },
                new Product { Name = "Gaming Mouse", Price = "$49.99" },
                new Product { Name = "Mechanical Keyboard", Price = "$89.99" },
                new Product { Name = "USB-C Hub", Price = "$39.99" },
                new Product { Name = "Phone Case", Price = "$19.99" },
                new Product { Name = "Screen Protector", Price = "$14.99" }
            };
        }

        private void OnSearchClicked(object sender, EventArgs e)
        {
            // Search functionality
        }

        private void OnAddToCartClicked(object sender, EventArgs e)
        {
            DisplayAlert("Success", "Product added to cart!", "OK");
        }
    }

    public class Product
    {
        public string Name { get; set; }
        public string Price { get; set; }
    }
}