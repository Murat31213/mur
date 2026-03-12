using Avalonia.Controls;
using Microsoft.EntityFrameworkCore;
using mur.Context;
using mur.Models;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Diagnostics;

namespace mur;

public partial class ProductWindow : Window
{
    User _user;
    private List<Product> _allProducts;

    public ProductWindow()
    {
        InitializeComponent();
    }

    public ProductWindow(User user)
    {
        InitializeComponent();
        _user = user;


        Task.Run(async () => await LoadDataAsync());
    }

    private async Task LoadDataAsync()
    {
        var context = new ZhukovContext();


        _allProducts = await context.Products.ToListAsync();
        Debug.WriteLine($"Загружено продуктов: {_allProducts?.Count ?? 0}");


        Avalonia.Threading.Dispatcher.UIThread.Post(() => UpdateProductList());
    }

    private void UpdateProductList()
    {
        if (_allProducts == null || _allProducts.Count == 0)
        {
            Debug.WriteLine("Нет продуктов для отображения");
            return;
        }

        var filteredProducts = _allProducts;

        if (!string.IsNullOrWhiteSpace(SearhBox?.Text))
        {
            var searchText = SearhBox.Text.ToLower();
            filteredProducts = _allProducts
                .Where(p => p.Name != null &&
                           p.Name.ToLower().Contains(searchText))
                .ToList();
        }
        ListProduct.ItemsSource = filteredProducts;

        Debug.WriteLine($"Отображается продуктов: {filteredProducts.Count}");
    }

    private void SearhBox_KeyUp(object? sender, Avalonia.Input.KeyEventArgs e)
    {
        UpdateProductList();
    }
}