using Shoes_demo_exam.Models;
using Shoes_demo_exam.Services;
using System;
using System.Collections.Generic;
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
    /// Логика взаимодействия для Ordersxaml.xaml
    /// </summary>
    public partial class Ordersxaml : Window
    {
        private DatabaseService _dbService;
        private List<Order>? _allOrders;
        public Ordersxaml()
        {
            InitializeComponent();
            _dbService = new DatabaseService();
            LoadData();
        }

        private async void LoadData()
        {
            try
            {
                User? _currentUser = App.CurrentUser;
                if (_currentUser != null)
                {
                    txtUserFIO.Text = _currentUser.Fio.ToString();
                    txtUserFIO.FontWeight = FontWeights.Normal;

                    txtUserRole.Text = _currentUser.Role.NameRole.ToString();
                    txtUserRole.FontWeight = FontWeights.Normal;

                    if (txtUserRole.Text == "Администратор")
                    {
                        btnAddOrder.Visibility = Visibility.Visible;
                    }
                }

                _allOrders = await _dbService.GetAllOrders();
                cardsControl.ItemsSource = _allOrders;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка!", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnListOfProduct_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }

        private void btnAddOrder_Click(object sender, RoutedEventArgs e)
        {
            OrderEditWindow orderEditWindow = new OrderEditWindow();
            orderEditWindow.Show();
            this.Close();
        }

        private void ContentControl_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var contentControl = sender as ContentControl;
            if (contentControl == null) return;

            var order = contentControl.DataContext as Order;
            if (order == null) return;

            if (App.CurrentUser != null && App.CurrentUser.Role.NameRole == "Администратор")
            {
                OrderEditWindow orderEditWindow = new OrderEditWindow(order.Id);
                orderEditWindow.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Только администратор может редактировать заказы!",
                      "Доступ запрещён",
                      MessageBoxButton.OK,
                      MessageBoxImage.Warning);
                return;
            }
        }
    }
}
