namespace WpfApp1.ViewModels;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using WpfApp1;
using WpfApp1.Models;

public class MainViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    void OnPropertyChanged([CallerMemberName] string? n = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));

    public ObservableCollection<Category> Categories { get; } = new();

    private Category? _selectedCategory;
    public Category? SelectedCategory
    {
        get => _selectedCategory;
        set
        {
            if (_selectedCategory == value) return;
            _selectedCategory = value;
            // cuando cambio de categoría, apunto al primer item
            SelectedItem = _selectedCategory?.Items.Count > 0 ? _selectedCategory.Items[0] : null;
            OnPropertyChanged();
        }
    }

    private FoodItem? _selectedItem;
    public FoodItem? SelectedItem
    {
        get => _selectedItem;
        set
        {
            if (_selectedItem == value) return;
            _selectedItem = value;
            OnPropertyChanged();
            GoToTabCommand.RaiseCanExecuteChanged();
            RateCommand.RaiseCanExecuteChanged();
        }
    }

    // 0 = Explorar, 1 = Detalle, 2 = Mapa
    private int _currentTab;
    public int CurrentTab
    {
        get => _currentTab;
        set
        {
            if (_currentTab == value) return;
            _currentTab = value;
            OnPropertyChanged();
        }
    }

    public DelegateCommand GoToTabCommand { get; }
    public DelegateCommand RateCommand { get; }

    public MainViewModel()
    {
        Seed();

        SelectedCategory = Categories.Count > 0 ? Categories[0] : null;
        SelectedItem = SelectedCategory?.Items.Count > 0 ? SelectedCategory.Items[0] : null;

        GoToTabCommand = new DelegateCommand(p =>
        {
            if (int.TryParse(p?.ToString(), out var idx)) CurrentTab = idx;
        }, p => SelectedItem != null);

        RateCommand = new DelegateCommand(p =>
        {
            if (SelectedItem is null) return;
            if (int.TryParse(p?.ToString(), out var stars))
                SelectedItem.AddRating(stars);
        }, p => SelectedItem != null);
    }

    private void Seed()
    {
        // Pizza
        var pizza = new Category { Name = "Pizza", IconPath = "img/pizza.png" };
        var pizzaItem = new FoodItem { Name = "Pizza", ImagePath = "img/pizza.png" };
        pizzaItem.Options.Add(new FoodOption { Name = "Sicilian Pizza" });
        pizzaItem.Options.Add(new FoodOption { Name = "Neapolitan Pizza" });
        pizzaItem.Options.Add(new FoodOption { Name = "New York-Style Pizza" });
        pizza.Items.Add(pizzaItem);

        // Burger
        var burger = new Category { Name = "Burger", IconPath = "img/hambu.png" };
        burger.Items.Add(new FoodItem { Name = "Hamburguesa", ImagePath = "img/hambu.png" });

        // Dessert
        var dessert = new Category { Name = "Dessert", IconPath = "img/torta.png" };
        dessert.Items.Add(new FoodItem { Name = "Torta", ImagePath = "img/torta.png" });

        // French (placeholder)
        var french = new Category { Name = "French", IconPath = "img/empanada.png" };

        // Drinks
        var drinks = new Category { Name = "Drinks", IconPath = "img/bebida.png" };
        drinks.Items.Add(new FoodItem { Name = "Bebida", ImagePath = "img/bebida.png" });

        // Chinese (placeholder)
        var chinese = new Category { Name = "Chinese", IconPath = "img/sushi.png" };

        Categories.Add(pizza);
        Categories.Add(burger);
        Categories.Add(dessert);
        Categories.Add(french);
        Categories.Add(drinks);
        Categories.Add(chinese);
    }
}
