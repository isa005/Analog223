using Avalonia.Controls;
using Avalonia.Interactivity;
using AdsBoard.Models;
using AdsBoard.ViewModels;

namespace AdsBoard;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }

    private void AddButton_Click(object? sender, RoutedEventArgs e)
    {
        var window = new AddListingWindow(() =>
        {
            if (DataContext is MainViewModel vm)
                vm.Refresh();
        });
        window.ShowDialog(this);
    }

    private void DeleteButton_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.DataContext is Listing listing)
        {
            if (DataContext is MainViewModel vm)
                vm.DeleteListing(listing);
        }
    }

    private void SearchBox_TextChanged(object? sender, TextChangedEventArgs e)
    {
        if (DataContext is MainViewModel vm && SearchBox != null)
            vm.SearchText = SearchBox.Text ?? "";
    }
}
