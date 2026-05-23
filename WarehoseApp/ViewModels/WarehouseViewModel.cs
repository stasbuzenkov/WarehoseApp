using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Linq;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using WarehouseApp.Data;
using WarehouseApp.Models;
using WarehouseApp.Services;

namespace WarehouseApp.ViewModels
{
    public class WarehouseViewModel : INotifyPropertyChanged
    {
        private readonly WarehouseContext _db = new WarehouseContext();
        private readonly InventoryService _service;

        public ObservableCollection<Product> AllProducts { get; set; } = new();
        public ObservableCollection<Category> Categories { get; set; } = new();

        private ObservableCollection<Product> _filteredProducts = new();
        public ObservableCollection<Product> FilteredProducts
        {
            get => _filteredProducts;
            set { _filteredProducts = value; OnPropertyChanged(); }
        }

        private Category? _selectedCategory;
        public Category? SelectedCategory
        {
            get => _selectedCategory;
            set { _selectedCategory = value; OnPropertyChanged(); ApplyFilter(); }
        }

        private Category? _categoryForNewProduct;
        public Category? CategoryForNewProduct
        {
            get => _categoryForNewProduct;
            set { _categoryForNewProduct = value; OnPropertyChanged(); }
        }

        public string NewName { get; set; } = "";
        public string NewSKU { get; set; } = "";
        public string NewCategoryName { get; set; } = "";

        public IRelayCommand AddCmd { get; }
        public IRelayCommand AddCategoryCmd { get; }
        public IRelayCommand ShowAllCmd { get; }

        public WarehouseViewModel()
        {
            _db.Initialize();
            _service = new InventoryService(_db);

            AddCmd = new RelayCommand(AddProduct);
            AddCategoryCmd = new RelayCommand(AddCategory);
            ShowAllCmd = new RelayCommand(() => { SelectedCategory = null; });

            Refresh();
        }

        public void Refresh()
        {
            _db.Products.Load();
            _db.Categories.Load();

            AllProducts.Clear();
            foreach (var p in _db.Products.ToList()) AllProducts.Add(p);

            Categories.Clear();
            foreach (var c in _db.Categories.ToList()) Categories.Add(c);

            if (CategoryForNewProduct == null) CategoryForNewProduct = Categories.FirstOrDefault();
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            if (SelectedCategory == null)
                FilteredProducts = new ObservableCollection<Product>(AllProducts);
            else
                FilteredProducts = new ObservableCollection<Product>(AllProducts.Where(p => p.CategoryId == SelectedCategory.Id));
        }

        private void AddCategory()
        {
            if (string.IsNullOrWhiteSpace(NewCategoryName)) return;
            _db.Categories.Add(new Category { Name = NewCategoryName });
            _db.SaveChanges();
            NewCategoryName = "";
            Refresh();
        }

        private void AddProduct()
        {
            if (string.IsNullOrWhiteSpace(NewName) || CategoryForNewProduct == null) return;
            _db.Products.Add(new Product { Name = NewName, SKU = NewSKU, CategoryId = CategoryForNewProduct.Id, Quantity = 0 });
            _db.SaveChanges();
            NewName = ""; NewSKU = "";
            Refresh();
        }

        
        public void SaveChangesToDb()
        {
            _db.SaveChanges();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "") => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }
}