using Microsoft.Win32;
using Shoes_demo_exam.Models;
using Shoes_demo_exam.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Shoes_demo_exam
{
    /// <summary>
    /// Логика взаимодействия для AddNewProduct.xaml
    /// </summary>
    public partial class AddNewProduct : Window
    {
        private DatabaseService _dbService;
        private string _productArticle;
        private bool _isEditMode;
        private string _selectedImagePath;
        private string _currentImagePath;

        public AddNewProduct()
        {
            InitializeComponent();
            _dbService = new DatabaseService();
            _isEditMode = false;
            txtTitle.Text = "Добавление товара";
            btnDelete.Visibility = Visibility.Collapsed;
            txtArticle.Visibility = Visibility.Collapsed;

            LoadComboBoxes();
        }

        public AddNewProduct(string article) : this()
        {
            _isEditMode = true;
            _productArticle = article;
            txtTitle.Text = "Редактирование товара";
            btnDelete.Visibility = Visibility.Visible;
            txtArticle.Visibility = Visibility.Visible;
            txtArticle.Text = article;
            txtArticle.IsReadOnly = true;

            LoadProductData();
        }

        private async void LoadComboBoxes()
        {
            try
            {
                cbGoodsName.ItemsSource = await _dbService.GetAllGoodsNames();
                cbCategory.ItemsSource = await _dbService.GetAllCategories();
                cbProducer.ItemsSource = await _dbService.GetAllProducers();
                cbSupplier.ItemsSource = await _dbService.GetAllSuppliers();
                cbUnit.ItemsSource = await _dbService.GetAllUnits();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки справочников: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void LoadProductData()
        {
            try
            {
                var product = await _dbService.GetProductByArticle(_productArticle);
                if (product == null)
                {
                    MessageBox.Show("Товар не найден!", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                    Close();
                    return;
                }

                cbGoodsName.SelectedValue = product.NameProductId;
                cbCategory.SelectedValue = product.CategoryId;
                cbProducer.SelectedValue = product.ProducerId;
                cbSupplier.SelectedValue = product.SupplierId;
                cbUnit.SelectedValue = product.UnitId;
                txtPrice.Text = product.Price.ToString();
                txtDiscount.Text = product.Discount.ToString();
                txtRemains.Text = product.Remains.ToString();
                txtDescription.Text = product.Description;

                _currentImagePath = product.ImagePath;
                if (!string.IsNullOrEmpty(_currentImagePath))
                {
                    string fullPath = System.IO.Path.Combine(
                        AppDomain.CurrentDomain.BaseDirectory,
                        "Images",
                        _currentImagePath
                    );

                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.UriSource = new Uri(fullPath);
                    bitmap.EndInit();
                    bitmap.Freeze();

                    imgPreview.Source = bitmap;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки товара: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnLoadImage_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog();
            dialog.Filter = "Изображения|*.jpg;*.png;*.";
            dialog.Title = "Выберите фото товара";

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    _selectedImagePath = dialog.FileName;
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.UriSource = new Uri(_selectedImagePath);
                    bitmap.EndInit();
                    bitmap.Freeze();

                    imgPreview.Source = bitmap;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки фото: {ex.Message}", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private string SaveImageToAppFolder()
        {
            if (string.IsNullOrEmpty(_selectedImagePath))
                return _currentImagePath;

            string imagesFolder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
            if (!Directory.Exists(imagesFolder))
                Directory.CreateDirectory(imagesFolder);

            string fileName = $"{Guid.NewGuid()}{System.IO.Path.GetExtension(_selectedImagePath)}";
            string destPath = System.IO.Path.Combine(imagesFolder, fileName);

            File.Copy(_selectedImagePath, destPath, true);

            if (!string.IsNullOrEmpty(_currentImagePath) && _currentImagePath != $"{fileName}")
            {
                try
                {
                    string oldPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", _currentImagePath);
                    if (File.Exists(oldPath))
                        File.Delete(oldPath);
                }
                catch
                {

                }

            }

            return $"{fileName}";
        }

        private bool ValidateInputs()
        {
            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Цена должна быть положительным числом!\nПример: 2999.99",
                              "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPrice.Focus();
                return false;
            }

            if (!int.TryParse(txtDiscount.Text, out int discount) || discount < 0 || discount > 100)
            {
                MessageBox.Show("Скидка должна быть целым числом от 0 до 100!",
                              "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtDiscount.Focus();
                return false;
            }


            if (!int.TryParse(txtRemains.Text, out int remains) || remains < 0)
            {
                MessageBox.Show("Количество не может быть отрицательным!",
                              "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtRemains.Focus();
                return false;
            }


            if (cbGoodsName.SelectedValue == null)
            {
                MessageBox.Show("Выберите наименование товара!", "Ошибка ввода",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                cbGoodsName.Focus();
                return false;
            }

            if (cbCategory.SelectedValue == null)
            {
                MessageBox.Show("Выберите категорию!", "Ошибка ввода",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                cbCategory.Focus();
                return false;
            }

            if (cbProducer.SelectedValue == null)
            {
                MessageBox.Show("Выберите производителя!", "Ошибка ввода",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                cbProducer.Focus();
                return false;
            }

            if (cbSupplier.SelectedValue == null)
            {
                MessageBox.Show("Выберите поставщика!", "Ошибка ввода",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                cbSupplier.Focus();
                return false;
            }

            if (cbUnit.SelectedValue == null)
            {
                MessageBox.Show("Выберите единицу измерения!", "Ошибка ввода",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                cbUnit.Focus();
                return false;
            }

            return true;
        }


        private async void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInputs())
                return;

            try
            {
                string imagePath = SaveImageToAppFolder();

                var product = new Product
                {
                    NameProductId = (int)cbGoodsName.SelectedValue,
                    CategoryId = (int)cbCategory.SelectedValue,
                    ProducerId = (int)cbProducer.SelectedValue,
                    SupplierId = (int)cbSupplier.SelectedValue,
                    UnitId = (int)cbUnit.SelectedValue,
                    Price = decimal.Parse(txtPrice.Text),
                    Discount = int.Parse(txtDiscount.Text),
                    Remains = int.Parse(txtRemains.Text),
                    Description = txtDescription.Text,
                    ImagePath = imagePath
                };

                if (_isEditMode)
                {
                    product.Article = _productArticle;
                    await _dbService.UpdateProduct(product);
                    MessageBox.Show("Товар успешно обновлён!", "Успех",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    await _dbService.AddProduct(product);
                    MessageBox.Show("Товар успешно добавлен!", "Успех",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                    MainWindow mainWindow = new MainWindow();
                    mainWindow.Show();
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private async void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Вы уверены, что хотите удалить этот товар?\n\n" +
                                         "Внимание! Если товар есть в заказах, удалить его нельзя.",
                                         "Подтверждение удаления",
                                         MessageBoxButton.YesNo,
                                         MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                bool deleted = await _dbService.DeleteProduct(_productArticle);

                if (deleted)
                {
                    MessageBox.Show("Товар успешно удалён!", "Успех",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                    MainWindow mainwindow = new MainWindow();
                    mainwindow.Show();
                    this.Close();

                }
                else
                {
                    MessageBox.Show("Нельзя удалить товар, который присутствует в заказах!",
                                  "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}
