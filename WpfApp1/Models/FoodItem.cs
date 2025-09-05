namespace WpfApp1.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;

public class FoodItem : INotifyPropertyChanged
{
    public string Name { get; set; } = "";
    public string ImagePath { get; set; } = "";
    public ObservableCollection<FoodOption> Options { get; set; } = new();

    private int _ratingCount;
    private int _ratingSum;
    public double AverageRating => _ratingCount == 0 ? 0 : (double)_ratingSum / _ratingCount;

    public void AddRating(int stars)
    {
        _ratingCount++;
        _ratingSum += stars;
        OnPropertyChanged(nameof(AverageRating));
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
