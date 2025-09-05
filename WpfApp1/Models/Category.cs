using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace WpfApp1.Models;
using System.Collections.ObjectModel;

public class Category
{
    public string Name { get; set; } = "";
    public string IconPath { get; set; } = ""; // ej: "img/pizza.png"
    public ObservableCollection<FoodItem> Items { get; set; } = new();
}
