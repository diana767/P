using P.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static System.Net.Mime.MediaTypeNames;

namespace P.Pages
{
    /// <summary>
    /// Логика взаимодействия для AddEditOrderPage.xaml
    /// </summary>
    public partial class AddEditOrderPage : Page
    {

        private readonly Day6RubForContext _db;
        private readonly Zakaz? _order;
        private readonly Action _onSaved;

        public string TitleText => _order == null ? "Добавление заказа" : "Редактирование заказа";

        public AddEditOrderPage(Zakaz? order, Day6RubForContext db, Action onSaved)
        {
            InitializeComponent();
            _order = order;
            _db = db;
            _onSaved = onSaved;
            DataContext = this;
            LoadComboBoxes();
            if (_order == null)
            {
                DateZakazPicker.SelectedDate = DateTime.Now;
                DateDostavPicker.SelectedDate = DateTime.Now.AddDays(3);
            }
            else
            {
                LoadOrderData();
            }
        }

        private void LoadComboBoxes()
        {
            StatusBox.ItemsSource = _db.Statuses.ToList();
            AdresBox.ItemsSource = _db.PunktVidachis.ToList();
        }

        private void LoadOrderData()
        {
            KodBox.Text = _order!.Kod.ToString();
            StatusBox.SelectedValue = _order.IdStatus;
            AdresBox.SelectedValue = _order.IdAdres;
            DateZakazPicker.SelectedDate = _order.DateZakaz.ToDateTime(TimeOnly.MinValue);
            DateDostavPicker.SelectedDate = _order.DateDostav.ToDateTime(TimeOnly.MinValue);
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(KodBox.Text, out int kod) || kod <= 0 ||
                StatusBox.SelectedItem is not Status status ||
                AdresBox.SelectedItem is not PunktVidachi adres ||
                DateZakazPicker.SelectedDate == null ||
                DateDostavPicker.SelectedDate == null)
            {
                MessageBox.Show("Проверьте правильность заполнения полей");
                return;
            }

            Zakaz order = _order ?? new Zakaz
            {
                IdZakaz = _db.Zakazs.Any() ? _db.Zakazs.Max(x => x.IdZakaz) + 1 : 1,
                IdUser = _db.Users.Any() ? _db.Users.First().IdUser : 1
            };

            order.Kod = kod;
            order.IdStatus = status.IdStatus;
            order.IdAdres = adres.IdPunkta;
            order.DateZakaz = DateOnly.FromDateTime(DateZakazPicker.SelectedDate.Value);
            order.DateDostav = DateOnly.FromDateTime(DateDostavPicker.SelectedDate.Value);

            if (_order == null)
                _db.Zakazs.Add(order);

            _db.SaveChanges();

            MessageBox.Show("Заказ сохранен");
            _onSaved?.Invoke();
            NavigationService.GoBack();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}

   