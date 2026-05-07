using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using P.Models;

namespace P.Pages
{
    public partial class MainPage : Page
    {
        private readonly Day6RubForContext _db = new Day6RubForContext();
        private ObservableCollection<Tovar> _allTovars = new();
        public ObservableCollection<Tovar> Tovars { get; set; } = new();
        public User CurrentUser { get; set; }

        public MainPage(User user)
        {
            InitializeComponent();
            CurrentUser = user;
            DataContext = this;

            // Настройка интерфейса в зависимости от роли
            SetupUIByRole();

            LoadSuppliers();
            LoadProducts(); // Переименовал для ясности
        }

        private void SetupUIByRole()
        {
            // Админ (IdRole=1) - все права
            if (CurrentUser.IdRole == 1)
            {
                AddBtn.Visibility = Visibility.Visible;
                DeleteBtn.Visibility = Visibility.Visible;
                OrdersBtn.Visibility = Visibility.Visible;
                FilterPanel.Visibility = Visibility.Visible;
            }
            // Менеджер (IdRole=2) - просмотр с фильтрацией и заказы
            else if (CurrentUser.IdRole == 2)
            {
                AddBtn.Visibility = Visibility.Collapsed;
                DeleteBtn.Visibility = Visibility.Collapsed;
                OrdersBtn.Visibility = Visibility.Visible;
                FilterPanel.Visibility = Visibility.Visible;
            }
            // Клиент (IdRole=3) и Гость (IdRole=4) - только просмотр
            else
            {
                AddBtn.Visibility = Visibility.Collapsed;
                DeleteBtn.Visibility = Visibility.Collapsed;
                OrdersBtn.Visibility = Visibility.Collapsed;
                FilterPanel.Visibility = Visibility.Collapsed;
            }
        }

        private void LoadSuppliers()
        {
            var suppliers = _db.Postavshiks.ToList();
            suppliers.Insert(0, new Postavshik { IdPost = 0, Name = "Все поставщики" });
            SupplierBox.ItemsSource = suppliers;
            SupplierBox.SelectedIndex = 0;
        }

        private void LoadProducts()
        {
            Tovars.Clear();
            var tovars = _db.Tovars
                .Include(m => m.IdCategoryNavigation)
                .Include(m => m.IdProizvodNavigation)
                .Include(m => m.IdPostNavigation)
                .Include(m => m.IdEdIzmNavigation)
                .ToList();

            foreach (var product in tovars)
            {
                // НИЧЕГО НЕ МЕНЯЕМ, просто добавляем как есть
                Tovars.Add(product);
            }

            _allTovars = new ObservableCollection<Tovar>(Tovars);
            ApplyFilters();
        }
        private void ApplyFilters()
        {
            var query = _allTovars.AsEnumerable();

            // Поиск
            if (!string.IsNullOrEmpty(SearchBox.Text))
            {
                var searchText = SearchBox.Text.ToLower();
                query = query.Where(x =>
                    (x.NameTovar?.ToLower().Contains(searchText) ?? false) ||
                    (x.Opisanie?.ToLower().Contains(searchText) ?? false) ||
                    (x.IdCategoryNavigation?.Category?.ToLower().Contains(searchText) ?? false) ||
                    (x.IdProizvodNavigation?.Name?.ToLower().Contains(searchText) ?? false) ||
                    (x.IdPostNavigation?.Name?.ToLower().Contains(searchText) ?? false));
            }

            // Фильтр по поставщику
            if (SupplierBox.SelectedItem is Postavshik supplier && supplier.IdPost != 0)
            {
                query = query.Where(x => x.IdPost == supplier.IdPost);
            }

            // Сортировка
            if (SortBox.SelectedIndex == 1)
                query = query.OrderBy(x => x.KolSklad);
            else if (SortBox.SelectedIndex == 2)
                query = query.OrderByDescending(x => x.KolSklad);
            else
                query = query.OrderBy(x => x.IdTovar); // Дефолтная сортировка

            Tovars = new ObservableCollection<Tovar>(query);
            ProductsList.ItemsSource = Tovars;
        }

        private void Search_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void Sort_Changed(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void Filter_Changed(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddEditProductPage(null, _db, () => LoadProducts()));
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsList.SelectedItem is not Tovar selected)
            {
                MessageBox.Show("Выберите товар для удаления", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            // Проверка наличия в заказах
            var inOrders = _db.SostavZakazs.Any(sz => sz.IdTovar == selected.IdTovar);
            if (inOrders)
            {
                MessageBox.Show("Нельзя удалить товар, который присутствует в заказах", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var result = MessageBox.Show($"Удалить товар \"{selected.NameTovar}\"?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _db.Tovars.Remove(selected);
                    _db.SaveChanges();
                    LoadProducts(); // Перезагружаем
                    MessageBox.Show("Товар удален", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ProductsList_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            // Только админ может редактировать
            if (CurrentUser.IdRole == 1 && ProductsList.SelectedItem is Tovar selected)
            {
                NavigationService.Navigate(new AddEditProductPage(selected, _db, () => LoadProducts()));
            }
        }

        private void Orders_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new OrdersPage(CurrentUser, _db));
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new LoginPage());
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)
                NavigationService.GoBack();
        }
    }
}