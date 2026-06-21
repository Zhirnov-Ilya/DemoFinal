using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml.Serialization;
using ShoesShop.Services;
using ShoesShop.Models;

namespace ShoesShop
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>

    public partial class MainWindow : Window
    {
        private DatabaseService _dbService;
        private List<Product> _allProducts;
        private List<Supplier> _allSuppliers;
        private String _searchText;
        private int? _selectedSupplierId = null;  
        private string _sortMode = "none";
        public MainWindow()
        {
            InitializeComponent();
            _dbService = new DatabaseService();
            LoadData();
            cbSupplier.ItemsSource = _allSuppliers;
        }


        private async void LoadData()
        {
            try
            {
                 User? _currentUser = App.CurrentUser;
                if (_currentUser != null && _currentUser.Role.NameRole != "Авторизированный клиент")
                {
                    txtUserFIO.Text += _currentUser.Fio.ToString();
                    txtUserFIO.FontWeight = FontWeights.Normal;
                    txtRole.Text += _currentUser.Role.NameRole.ToString();
                    txtRole.FontWeight = FontWeights.Normal;
                    InfoUser.Visibility = Visibility.Visible;
                    txtPanel.Visibility = Visibility.Visible;
                    btnOrders.Visibility = Visibility.Visible;
                    if (_currentUser.Role.NameRole == "Администратор")
                    {
                        btnAddProduct.Visibility = Visibility.Visible;
                    }
                }

                _allProducts = await _dbService.GetAllProducts();
                cardsControl.ItemsSource = _allProducts;

                _allSuppliers = await _dbService.GetAllSuppliers();

                _allSuppliers.Insert(0, new Supplier { Id = 0, NameSupplier = "Все поставщики" });

                cbSupplier.ItemsSource = _allSuppliers;
                cbSupplier.DisplayMemberPath = "NameSupplier";
                cbSupplier.SelectedValuePath = "Id";
                cbSupplier.SelectedIndex = 0;

                ApplyFilter();

            }
            catch (Exception ex) 
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка!", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            App.CurrentUser = null;
            var LoginWindow = new LoginWindow();
            LoginWindow.Show();
            this.Close();
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e) 
        {
            _searchText = txtSearch.Text;
            ApplyFilter();
        }

        private void CbSupplier_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbSupplier.SelectedValue != null)
            {
                int id = (int)cbSupplier.SelectedValue;
                _selectedSupplierId = id == 0 ? null : id;
                ApplyFilter();
            }
        }

        private void CbSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbSort.SelectedItem is ComboBoxItem item)
            {
                _sortMode = item.Tag?.ToString() ?? "none";
                ApplyFilter();
            }
        }

        private void BtnAddProduct_Click(object sender, RoutedEventArgs e) 
        {
                AddNewProduct addNewProduct = new AddNewProduct();
                addNewProduct.Show();
                this.Close();
            
        }

        private void ApplyFilter()
        {
            if (_allProducts == null) return;

            var filtered = _allProducts.AsEnumerable();

            if (!string.IsNullOrEmpty(_searchText))
            {
                string search = _searchText.ToLower();
                filtered = filtered.Where(p => p.SearchText.Contains(search));
            }

            if (_selectedSupplierId.HasValue && _selectedSupplierId.Value > 0)
            {
                filtered = filtered.Where(p => p.SupplierId == _selectedSupplierId.Value);
            }

            if (_sortMode == "asc")
            {
                filtered = filtered.OrderBy(p => p.Remains);
            }
            else if (_sortMode == "desc")
            {
                filtered = filtered.OrderByDescending(p => p.Remains);
            }
            else
            {
                filtered = filtered.OrderBy(p => p.Article);
            }

            cardsControl.ItemsSource = filtered.ToList();
        }

        private void ContentControl_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var contentControl = sender as ContentControl;
            if (contentControl == null) return;

            var product = contentControl.DataContext as Product;
            if (product == null) return;

            if (App.CurrentUser != null && App.CurrentUser.Role.NameRole == "Администратор")
            {
                AddNewProduct addNewProduct = new AddNewProduct(product.Article);
                addNewProduct.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Только администратор может редактировать товары!",
                      "Доступ запрещён",
                      MessageBoxButton.OK,
                      MessageBoxImage.Warning);
                return;
            }
        }

        private void btnOrders_Click(object sender, RoutedEventArgs e)
        {
            Ordersxaml ordersXaml = new Ordersxaml();
            ordersXaml.Show();
            this.Close();
        }
    }
}