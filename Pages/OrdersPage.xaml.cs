using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using P.Models;

namespace P.Pages
{
    public partial class OrdersPage : Page
    {
        private readonly Day6RubForContext _db;
        private readonly User _currentUser;

        public OrdersPage(User user, Day6RubForContext db)
        {
            InitializeComponent();
            _currentUser = user;
            _db = db;

            if (_currentUser.IdRole != 1)
                DeleteBtn.Visibility = Visibility.Collapsed;

            LoadOrders();
        }

        private void LoadOrders()
        {
            OrdersList.ItemsSource = _db.Zakazs
                .Include(x => x.IdStatusNavigation)
                .Include(x => x.IdAdresNavigation)
                .ToList();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (OrdersList.SelectedItem is not Zakaz order)
            {
                MessageBox.Show("Выберите заказ");
                return;
            }

            if (MessageBox.Show($"Удалить заказ №{order.IdZakaz}?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                _db.Zakazs.Remove(order);
                _db.SaveChanges();
                LoadOrders();
                MessageBox.Show("Заказ удален");
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}