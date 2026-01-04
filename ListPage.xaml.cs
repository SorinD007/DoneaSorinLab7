namespace DoneaSorinLab7;
using DoneaSorinLab7.Models;

public partial class ListPage : ContentPage
{
    public ListPage()
    {
        InitializeComponent();
    }

    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList?)BindingContext;

        if (slist != null && !string.IsNullOrWhiteSpace(slist.Description))
        {
            slist.Date = DateTime.UtcNow;
            await App.Database.SaveShopListAsync(slist);
            await Navigation.PopAsync();
        }
    }

    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList?)BindingContext;

        if (slist != null)
        {
            await App.Database.DeleteShopListAsync(slist);
            await Navigation.PopAsync();
        }
    }

    async void OnChooseButtonClicked(object sender, EventArgs e)
    {

        if (BindingContext is ShopList slist)
        {
            await Navigation.PushAsync(new ProductPage(slist)
            {
                BindingContext = new Product()
            });
        }
    }


    async void OnDeleteItemButtonClicked(object sender, EventArgs e)
    {

        if (listView.SelectedItem is Product selectedProduct)
        {
            var shopl = (ShopList)BindingContext;


            await App.Database.DeleteListProductAsync(shopl.ID, selectedProduct.ID);


            listView.ItemsSource = await App.Database.GetListProductsAsync(shopl.ID);
        }
        else
        {
            await DisplayAlert("Selection Error", "Please select a product to delete.", "OK");
        }
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is ShopList shopl && shopl.ID != 0)
        {

            listView.ItemsSource = await App.Database.GetListProductsAsync(shopl.ID);
        }
    }
}