using P.Models;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace P.Pages
{
    /// <summary>
    /// Логика взаимодействия для LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        private readonly Day6RubForContext _db = new Day6RubForContext();
        public LoginPage()
        {
            InitializeComponent();
        }

        private void VhodPolzovatel(object sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text.Trim();
            string password = PasswordBox1.Text.Trim();

            var users = _db.Users.ToList();
            var user = users.FirstOrDefault(u => u.Login.Trim() == login && u.Password.Trim() == password);
            if (user == null)
            {
                MessageBox.Show("неверный логин или пароль");
            }
            else { NavigationService.Navigate(new MainPage(user)); }
        }

        private void VhodGost(object sender, RoutedEventArgs e)
        {
            var guest = new User
            {
                IdRole = 4,
                Fio = "Гость"

            };
            NavigationService.Navigate(new MainPage(guest));
        }
    }
}
