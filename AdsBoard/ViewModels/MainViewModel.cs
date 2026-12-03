using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using AdsBoard.Data;
using AdsBoard.Models;

namespace AdsBoard.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private Category? _selectedCategory;
    private string _searchText = "";

    public ObservableCollection<Category> Categories { get; } = new();
    public ObservableCollection<Listing> Listings { get; } = new();

    public Category? SelectedCategory
    {
        get => _selectedCategory;
        set
        {
            _selectedCategory = value;
            OnPropertyChanged();
            RefreshListings();
        }
    }

    public string SearchText
    {
        get => _searchText;
        set
        {
            _searchText = value;
            RefreshListings();
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public MainViewModel()
    {
        Refresh();
    }

    public void Refresh()
    {
        using var db = CreateContext();

        Categories.Clear();
        Categories.Add(new Category { Id = 0, Name = "Все категории" });
        foreach (var category in db.Categories.OrderBy(c => c.Name).ToList())
            Categories.Add(category);

        if (SelectedCategory != null)
        {
            SelectedCategory = Categories.FirstOrDefault(c => c.Id == SelectedCategory.Id)
                               ?? Categories[0];
        }

        RefreshListings();
    }

    public void RefreshListings()
    {
        using var db = CreateContext();

        IQueryable<Listing> query = db.Listings
            .Include(l => l.Category)
            .OrderByDescending(l => l.CreatedAt);

        var selectedId = SelectedCategory?.Id;
        if (selectedId is > 0)
            query = query.Where(l => l.CategoryId == selectedId);

        var search = _searchText.Trim().ToLower();
        if (search.Length > 0)
        {
            query = query.Where(l =>
                l.Title.ToLower().Contains(search) ||
                l.Description.ToLower().Contains(search));
        }

        Listings.Clear();
        foreach (var item in query.ToList())
            Listings.Add(item);
    }

    public void DeleteListing(Listing listing)
    {
        using var db = CreateContext();
        var item = db.Listings.Find(listing.Id);
        if (item != null)
        {
            db.Listings.Remove(item);
            db.SaveChanges();
        }
        RefreshListings();
    }

    public static ApplicationDbContext CreateContext() =>
        new(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite("Data Source=adsboard.db")
            .Options);

    private void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
