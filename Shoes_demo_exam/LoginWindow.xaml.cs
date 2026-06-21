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
    public partial class LoginWindow : Window
    {
        private DatabaseService _dbService;
        public LoginWindow()
        {
            InitializeComponent();
            _dbService = new DatabaseService();
            CheckConnection();
        }

        private async void CheckConnection()
        {
            bool isConnected = await _dbService.TestConnection();
            if (isConnected == true)
            {
                txtStatus.Text = "Успешно подключено к БД!";
                txtStatus.Foreground = Brushes.Green;
            }
            else
            {
                txtStatus.Text = "Ошибка подключения к базе данных!";
                txtStatus.Foreground = Brushes.Red;
            }
        }

        private async void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var user = await _dbService.GetUserByLoginPassword(login, password);

                if (user != null)
                {
                    App.CurrentUser = user;
                    var mainWindow = new MainWindow();
                    mainWindow.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при входе: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void BtnGuest_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}
