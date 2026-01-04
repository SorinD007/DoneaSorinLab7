using DoneaSorinLab7.Models;
using System.Collections.Generic;

namespace DoneaSorinLab7
{
    public partial class ProductPage : ContentPage
    {
        ShopList sl;

        public ProductPage(ShopList slist)
        {
            InitializeComponent();
            sl = slist;
        }

        async void OnSaveButtonClicked(object sender, EventArgs e)
        {
            if (BindingContext is Product product)
            {
                await App.Database.SaveProductAsync(product);
                listView.ItemsSource = await App.Database.GetProductsAsync();
            }
        }

        async void OnDeleteButtonClicked(object sender, EventArgs e)
        {
            if (listView.SelectedItem is Product product)
            {
                await App.Database.DeleteProductAsync(product);
                listView.ItemsSource = await App.Database.GetProductsAsync();
            }
        }

        async void OnAddButtonClicked(object sender, EventArgs e)
        {
            if (listView.SelectedItem is Product p)
            {
                var lp = new ListProduct()
                {
                    ShopListID = sl.ID,
                    ProductID = p.ID
                };
                await App.Database.SaveListProductAsync(lp);
                await Navigation.PopAsync();
            }
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            listView.ItemsSource = await App.Database.GetProductsAsync();
        }
    }
}