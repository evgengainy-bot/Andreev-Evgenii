using System.Windows;
using Microsoft.Win32;
using pgDataAccess.Models;

namespace WpfApp
{
    public partial class EditProductWindow : Window
    {
        public Product Product { get; private set; }

        public EditProductWindow(Product product = null)
        {
            InitializeComponent();

            if (product != null)
            {
                Product = new Product
                {
                    Article = product.Article,
                    Name = product.Name,
                    Unit = product.Unit,
                    Price = product.Price,
                    DiscountPercent = product.DiscountPercent,
                    StockQuantity = product.StockQuantity,
                    Description = product.Description,
                    PhotoPath = product.PhotoPath
                };
                LoadData();
            }
            else
            {
                Product = new Product { Unit = "шт", PhotoPath = "picture.png" };
            }
        }

        private void LoadData()
        {
            txtName.Text = Product.Name;
            txtPrice.Text = Product.Price.ToString();
            txtDiscount.Text = Product.DiscountPercent.ToString();
            txtQuantity.Text = Product.StockQuantity.ToString();
            txtUnit.Text = Product.Unit;
            txtDescription.Text = Product.Description;
            txtPhotoPath.Text = Product.PhotoPath;
        }

        private void BtnSelectPhoto_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog();
            dialog.Filter = "Image files (*.jpg;*.png)|*.jpg;*.png";
            dialog.InitialDirectory = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images");

            if (dialog.ShowDialog() == true)
            {
                string fileName = System.IO.Path.GetFileName(dialog.FileName);
                string destPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images", fileName);

                if (!System.IO.File.Exists(destPath))
                {
                    System.IO.File.Copy(dialog.FileName, destPath);
                }

                txtPhotoPath.Text = fileName;
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите наименование товара", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Введите корректную цену", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Product.Name = txtName.Text;
            Product.Price = price;
            Product.DiscountPercent = string.IsNullOrWhiteSpace(txtDiscount.Text) ? 0 : decimal.Parse(txtDiscount.Text);
            Product.StockQuantity = string.IsNullOrWhiteSpace(txtQuantity.Text) ? 0 : int.Parse(txtQuantity.Text);
            Product.Unit = txtUnit.Text;
            Product.Description = txtDescription.Text;
            Product.PhotoPath = txtPhotoPath.Text;

            DialogResult = true;
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}