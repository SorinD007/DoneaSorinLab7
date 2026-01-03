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

        if (slist != null)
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
}