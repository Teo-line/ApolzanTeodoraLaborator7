using ApolzanTeodoraLaborator7.Models;
using ApolzanTeodoraLaborator7.Data;
namespace ApolzanTeodoraLaborator7;


public partial class ListEntryPage : ContentPage
{
    readonly IShopListService service;
    List<ShopList> allShopLists = new();
    public ListEntryPage(IShopListService service)
    {
        InitializeComponent();
        this.service = service;
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            await DisplayAlertAsync("Fără conexiune",
            "Verificați conexiunea la internet.", "OK");
            return;
        }
        try
        {
            await LoadShopListsAsync();
        }
        catch (HttpRequestException ex)
        {
            await DisplayAlertAsync("Eroare",
            $"Listele nu au putut fi încărcate: {ex.Message}", "OK");
        }
    }
    async void OnShopListAddedClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string,
       object>
        {
            ["ShopList"] = new ShopList()
        });
    }

    private async Task LoadShopListsAsync()
    {
        allShopLists = await service.GetShopListsAsync();
        collectionView.ItemsSource = allShopLists;
    }

    async void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        string searchText = e.NewTextValue ?? "";

        try
        {
            if (string.IsNullOrWhiteSpace(searchText))
            {
                await LoadShopListsAsync();
            }
            else
            {
                var results = await service.SearchShopListsAsync(searchText);
                collectionView.ItemsSource = results;
            }
        }
        catch (HttpRequestException ex)
        {
            await DisplayAlertAsync(
                "Eroare",
                $"Căutarea nu a putut fi efectuată: {ex.Message}",
                "OK");
        }
    }

    async void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not ShopList slist)
            return;
        collectionView.SelectedItem = null;
        await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string,
       object>
        {
            ["ShopList"] = slist
        });
    }

    async void OnRefreshing(object? sender, EventArgs e)
    {
        try
        {
            await LoadShopListsAsync();
        }
        catch (HttpRequestException ex)
        {
            await DisplayAlertAsync(
                "Eroare",
                $"Listele nu au putut fi reîncărcate: {ex.Message}",
                "OK");
        }
        finally
        {
            if (sender is RefreshView refreshView)
            {
                refreshView.IsRefreshing = false;
            }
        }
    }
}

