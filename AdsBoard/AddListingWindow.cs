using AdsBoard.Data;
using AdsBoard.Models;
using AdsBoard.ViewModels;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using System;
using System.Linq;

namespace AdsBoard;

public class AddListingWindow : Window
{
    private readonly Action _onSaved;

    private readonly TextBox _titleBox = new();
    private readonly TextBox _descriptionBox = new() { Height = 70, AcceptsReturn = true };
    private readonly TextBox _priceBox = new();
    private readonly TextBox _phoneBox = new();
    private readonly ComboBox _categoryBox = new() { MinWidth = 250 };
    private readonly TextBlock _errorText = new()
    {
        Foreground = Brushes.Red,
        TextWrapping = TextWrapping.Wrap
    };

    public AddListingWindow(Action onSaved)
    {
        _onSaved = onSaved;

        Title = "Новое объявление";
        Width = 480;
        SizeToContent = SizeToContent.Height;
        CanResize = false;

        var layout = new StackPanel { Margin = new Thickness(15), Spacing = 8 };

        layout.Children.Add(new TextBlock
        {
            Text = "Новое объявление",
            FontSize = 20,
            FontWeight = FontWeight.Bold
        });

        layout.Children.Add(new TextBlock { Text = "Заголовок" });
        layout.Children.Add(_titleBox);

        layout.Children.Add(new TextBlock { Text = "Описание" });
        layout.Children.Add(_descriptionBox);

        layout.Children.Add(new TextBlock { Text = "Цена (руб.)" });
        layout.Children.Add(_priceBox);

        layout.Children.Add(new TextBlock { Text = "Телефон" });
        layout.Children.Add(_phoneBox);

        layout.Children.Add(new TextBlock { Text = "Категория" });
        layout.Children.Add(_categoryBox);

        layout.Children.Add(_errorText);

        var buttons = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Right,
            Spacing = 10,
            Margin = new Thickness(0, 10, 0, 0)
        };

        var cancelButton = new Button { Content = "Отмена" };
        cancelButton.Click += CancelButton_Click;

        var saveButton = new Button { Content = "Сохранить", IsDefault = true };
        saveButton.Click += SaveButton_Click;

        buttons.Children.Add(cancelButton);
        buttons.Children.Add(saveButton);
        layout.Children.Add(buttons);

        Content = layout;

        // Заполняем список категорий из базы
        using var db = MainViewModel.CreateContext();
        _categoryBox.ItemsSource = db.Categories.OrderBy(c => c.Name).ToList();
        if (_categoryBox.ItemCount > 0)
            _categoryBox.SelectedIndex = 0;
    }

    private void SaveButton_Click(object? sender, RoutedEventArgs e)
    {
        var title = _titleBox.Text?.Trim() ?? "";
        var phone = _phoneBox.Text?.Trim() ?? "";

        if (string.IsNullOrEmpty(title))
        {
            _errorText.Text = "Введите заголовок объявления.";
            return;
        }

        if (_categoryBox.SelectedItem is not Category category)
        {
            _errorText.Text = "Выберите категорию.";
            return;
        }

        decimal.TryParse(_priceBox.Text?.Trim(), out var price);

        using var db = MainViewModel.CreateContext();
        db.Listings.Add(new Listing
        {
            Title = title,
            Description = _descriptionBox.Text?.Trim() ?? "",
            Price = price,
            Phone = phone,
            CategoryId = category.Id,
            CreatedAt = DateTime.Now
        });
        db.SaveChanges();

        _onSaved();
        Close();
    }

    private void CancelButton_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}
