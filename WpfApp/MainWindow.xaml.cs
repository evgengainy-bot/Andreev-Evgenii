using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;
using System.Windows.Input;
using pgDataAccess.Models;

namespace WpfApp
{
    public partial class MainWindow : Window
    {
        private List<Product> _products;

        public MainWindow()
        {
            InitializeComponent();
            LoadProducts();
        }

        private void LoadProducts()
        {
            _products = GetTestData();
            RefreshImages();
            ProductsGrid.ItemsSource = _products;
        }

        private void RefreshImages()
        {
            string imageFolder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images");

            foreach (var p in _products)
            {
                if (!string.IsNullOrEmpty(p.PhotoPath))
                {
                    string fullPath = System.IO.Path.Combine(imageFolder, p.PhotoPath);
                    p.FullPhotoPath = System.IO.File.Exists(fullPath) ? fullPath : System.IO.Path.Combine(imageFolder, "picture.png");
                }
                else
                {
                    p.FullPhotoPath = System.IO.Path.Combine(imageFolder, "picture.png");
                }
            }
        }

        private void RefreshGrid()
        {
            RefreshImages();
            ProductsGrid.ItemsSource = null;
            ProductsGrid.ItemsSource = _products;
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var editWindow = new EditProductWindow();
            if (editWindow.ShowDialog() == true)
            {
                editWindow.Product.Article = GenerateNewArticle();
                _products.Add(editWindow.Product);
                RefreshGrid();
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var product = ProductsGrid.SelectedItem as Product;
            if (product == null)
            {
                MessageBox.Show("Выберите товар для удаления", "Andreev Shop", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Удалить товар \"{product.Name}\"?", "Andreev Shop",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                _products.Remove(product);
                RefreshGrid();
            }
        }

        private void ProductsGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var product = ProductsGrid.SelectedItem as Product;
            if (product == null) return;

            var editWindow = new EditProductWindow(product);
            if (editWindow.ShowDialog() == true)
            {
                var index = _products.FindIndex(p => p.Article == product.Article);
                if (index >= 0)
                {
                    _products[index] = editWindow.Product;
                }
                RefreshGrid();
            }
        }

        private string GenerateNewArticle()
        {
            var lastArticle = _products.OrderByDescending(p => p.Article).FirstOrDefault()?.Article;
            if (string.IsNullOrEmpty(lastArticle)) return "AN001";

            var numericPart = System.Text.RegularExpressions.Regex.Match(lastArticle, @"\d+").Value;
            if (int.TryParse(numericPart, out int num))
            {
                return $"{lastArticle.Substring(0, lastArticle.Length - numericPart.Length)}{(num + 1).ToString().PadLeft(numericPart.Length, '0')}";
            }
            return lastArticle + "1";
        }

        private List<Product> GetTestData()
        {
            return new List<Product>
            {
                new Product { Article = "AN001", Name = "Кроссовки Air", Unit = "шт", Price = 8990, DiscountPercent = 20, StockQuantity = 12, Description = "Спортивные кроссовки", PhotoPath = "1.jpg" },
                new Product { Article = "AN002", Name = "Ботинки Winter", Unit = "шт", Price = 12990, DiscountPercent = 5, StockQuantity = 0, Description = "Тёплые зимние ботинки", PhotoPath = "2.jpg" },
                new Product { Article = "AN003", Name = "Сандалии Summer", Unit = "шт", Price = 3490, DiscountPercent = 0, StockQuantity = 25, Description = "Лёгкие сандалии", PhotoPath = "3.jpg" },
                new Product { Article = "AN004", Name = "Туфли Classic", Unit = "шт", Price = 5990, DiscountPercent = 10, StockQuantity = 8, Description = "Классические туфли", PhotoPath = "4.jpg" },
                new Product { Article = "AN005", Name = "Кеды Youth", Unit = "шт", Price = 4490, DiscountPercent = 0, StockQuantity = 18, Description = "Повседневные кеды", PhotoPath = "5.jpg" },
                new Product { Article = "AN006", Name = "Сапоги High", Unit = "шт", Price = 15990, DiscountPercent = 15, StockQuantity = 5, Description = "Высокие сапоги", PhotoPath = "6.jpg" },
                new Product { Article = "AN007", Name = "Лоферы", Unit = "шт", Price = 6990, DiscountPercent = 7, StockQuantity = 10, Description = "Удобные лоферы", PhotoPath = "7.jpg" },
                new Product { Article = "AN008", Name = "Мокасины", Unit = "шт", Price = 5490, DiscountPercent = 0, StockQuantity = 14, Description = "Мягкие мокасины", PhotoPath = "8.jpg" },
                new Product { Article = "AN009", Name = "Слипоны", Unit = "шт", Price = 3990, DiscountPercent = 0, StockQuantity = 22, Description = "Слипоны на каждый день", PhotoPath = "9.jpg" },
                new Product { Article = "AN010", Name = "Треккинговые", Unit = "шт", Price = 11990, DiscountPercent = 25, StockQuantity = 3, Description = "Для активного отдыха", PhotoPath = "10.jpg" }
            };
        }

       
        private void ProductsGrid_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            var product = e.Row.Item as Product;
            if (product != null)
            {
                
                if (product.DiscountPercent > 15)
                {
                    e.Row.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2E8B57"));
                    e.Row.Foreground = Brushes.White;
                }
                
                else if (product.StockQuantity == 0)
                {
                    e.Row.Background = Brushes.LightBlue;
                    e.Row.Foreground = Brushes.Black;
                }
                
                else
                {
                    e.Row.Background = Brushes.White;
                    e.Row.Foreground = Brushes.Black;
                }
            }
        }
    }
}