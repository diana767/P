using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using P.Models;
using System.Windows.Input;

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
            {
                AddBtn.Visibility = Visibility.Collapsed;
                EditBtn.Visibility = Visibility.Collapsed;
                DeleteBtn.Visibility = Visibility.Collapsed;
            }

            LoadOrders();
        }

        private void LoadOrders()
        {
            OrdersList.ItemsSource = _db.Zakazs
                .Include(x => x.IdStatusNavigation)
                .Include(x => x.IdAdresNavigation)
                .OrderBy(x => x.IdZakaz)
                .ToList();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddEditOrderPage(null, _db, LoadOrders));
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (OrdersList.SelectedItem is not Zakaz order)
            {
                MessageBox.Show("Выберите заказ");
                return;
            }

            NavigationService.Navigate(new AddEditOrderPage(order, _db, LoadOrders));
        }

        private void OrdersList_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (_currentUser.IdRole == 1 && OrdersList.SelectedItem is Zakaz order)
            {
                NavigationService.Navigate(new AddEditOrderPage(order, _db, LoadOrders));
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (OrdersList.SelectedItem is not Zakaz order)
            {
                MessageBox.Show("Выберите заказ");
                return;
            }

            if (MessageBox.Show("Удалить заказ?", "Подтверждение", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                return;

            _db.Database.ExecuteSqlInterpolated($"DELETE FROM SostavZakaz WHERE IdZakaz = {order.IdZakaz}");
            _db.Zakazs.Remove(order);
            _db.SaveChanges();
            LoadOrders();

            MessageBox.Show("Заказ удален");
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
