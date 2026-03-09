using Microsoft.Maui.Controls;
using System.Collections.ObjectModel;

namespace BuyalotAppNew
{
    public partial class ViewCartPage : ContentPage
    {
        public ObservableCollection<CartItem> CartItems { get; set; }

        public ViewCartPage()
        {
            InitializeComponent();
            LoadCartItems();
            CartItemsCollection.ItemsSource = CartItems;
        }

        private void LoadCartItems()
        {
            CartItems = new ObservableCollection<CartItem>
            {
                new CartItem { Name = "Wireless Headphones", Price = "$99.99", Quantity = 1 },
                new CartItem { Name = "Smart Watch", Price = "$199.99", Quantity = 1 }
            };
        }

        private async void OnCheckoutClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Checkout", "Proceeding to checkout...", "OK");
        }
    }

    public class CartItem
    {
        public string Name { get; set; }
        public string Price { get; set; }
        public int Quantity { get; set; }
    }
}