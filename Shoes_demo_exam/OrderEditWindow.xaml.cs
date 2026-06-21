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
    /// Логика взаимодействия для OrderEditWindow.xaml
    /// </summary>
    public partial class OrderEditWindow : Window
    {
        private DatabaseService _dbService;
        private int? _orderId;
        private bool _isEditMode;

        public OrderEditWindow()
        {
            InitializeComponent();
            _dbService = new DatabaseService();
            _isEditMode = false;
            txtTitle.Text = "Добавление заказа";
            btnDelete.Visibility = Visibility.Collapsed;
            txtId.Visibility = Visibility.Collapsed;

            LoadComboBoxes();
            SetDefaultDates();
        }

        public OrderEditWindow(int id) : this()
        {
            _isEditMode = true;
            _orderId = id;
            txtTitle.Text = "Редактирование заказа";
            btnDelete.Visibility = Visibility.Visible;
            txtId.Visibility = Visibility.Visible;

            LoadOrderData();
        }

        private void SetDefaultDates()
        {
            dpDateCreation.SelectedDate = DateTime.Today;
            dpDateDelivery.SelectedDate = DateTime.Today.AddDays(3);
        }

        private async void LoadComboBoxes()
        {
            try
            {
                cbStatus.ItemsSource = await _dbService.GetAllStatuses();
                cbStatus.DisplayMemberPath = "StatusName";
                cbStatus.SelectedValuePath = "Id";

                cbPickUpPoint.ItemsSource = await _dbService.GetAllPickUpPoints();
                cbPickUpPoint.DisplayMemberPath = "Adress";
                cbPickUpPoint.SelectedValuePath = "Id";

                if (cbStatus.Items.Count > 0)
                    cbStatus.SelectedIndex = 0;
                if (cbPickUpPoint.Items.Count > 0)
                    cbPickUpPoint.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void LoadOrderData()
        {
            try
            {
                var order = await _dbService.GetOrderById(_orderId.Value);
                if (order == null)
                {
                    MessageBox.Show("Заказ не найден!", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                    Close();
                    return;
                }

                txtId.Text = order.Id.ToString();
                cbStatus.SelectedValue = order.StatusId;
                cbPickUpPoint.SelectedValue = order.PickUpPointId;
                dpDateCreation.SelectedDate = new DateTime(order.DateCreation.Value.Year, order.DateCreation.Value.Month, order.DateCreation.Value.Day);
                dpDateDelivery.SelectedDate = new DateTime(order.DateDelivery.Value.Year, order.DateDelivery.Value.Month, order.DateDelivery.Value.Day);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заказа: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool ValidateInputs()
        {
            if (cbStatus.SelectedValue == null)
            {
                MessageBox.Show("Выберите статус заказа!", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (cbPickUpPoint.SelectedValue == null)
            {
                MessageBox.Show("Выберите пункт выдачи!", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (dpDateCreation.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату заказа!", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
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
                var order = new Order
                {
                    StatusId = (int)cbStatus.SelectedValue,
                    PickUpPointId = (int)cbPickUpPoint.SelectedValue,
                    DateCreation = DateOnly.FromDateTime(dpDateCreation.SelectedDate.Value),
                    DateDelivery = DateOnly.FromDateTime(dpDateDelivery.SelectedDate.Value),
                    UserId = App.CurrentUser?.Id ?? 1,
                    SpecialCode = new Random().Next(1000, 9999)
                };

                if (_isEditMode)
                {
                    order.Id = _orderId.Value;
                    await _dbService.UpdateOrder(order);
                    MessageBox.Show("Заказ успешно обновлён!", "Успех",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {

                    await _dbService.AddOrder(order);
                    MessageBox.Show("Заказ успешно добавлен!", "Успех",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                }

                Ordersxaml ordersxaml = new Ordersxaml();
                ordersxaml.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.InnerException}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Вы уверены, что хотите удалить этот заказ?",
                                         "Подтверждение удаления",
                                         MessageBoxButton.YesNoCancel,
                                         MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                bool deleted = await _dbService.DeleteOrder(_orderId.Value);

                if (deleted)
                {
                    MessageBox.Show("Заказ успешно удалён!", "Успех",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                    Ordersxaml ordersxaml = new Ordersxaml();
                    ordersxaml.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Не удалось удалить заказ!", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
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
            Ordersxaml ordersxaml = new Ordersxaml();
            ordersxaml.Show();
            this.Close();
        }

    }
}
