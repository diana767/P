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
        private ObservableCollection<Tovar> _allTovars = new ObservableCollection<Tovar>();
        public User CurrentUser { get; set; }
        public MainPage(User user)
        {
            InitializeComponent();
            CurrentUser = user;
            DataContext = this;
            SortBox.SelectedIndex = 0;
            SetupUIByPole();
            LoadSuppliers();
            LoadProducts();
        }

        private void LoadSuppliers()
        {
            var suppliers = _db.Postavshiks.ToList();
            suppliers.Insert(0, new Postavshik { IdPost = 0, Name = "Все поставщики" });
            SupplierBox.ItemsSource = suppliers;
            SupplierBox.SelectedIndex = 0;
        }

        private void SetupUIByPole()
        {
            if (CurrentUser.IdRole == 1)
            {
                AddBtn.Visibility = Visibility.Visible;
                DeleteBtn.Visibility = Visibility.Visible;
                OrdersBtn.Visibility = Visibility.Visible;
                FilterPanel.Visibility = Visibility.Visible;
            }
            else if (CurrentUser.IdRole == 2)
            {
                AddBtn.Visibility = Visibility.Collapsed;
                DeleteBtn.Visibility = Visibility.Collapsed;
                OrdersBtn.Visibility = Visibility.Visible;
                FilterPanel.Visibility = Visibility.Visible;
            }
            else
            {
                AddBtn.Visibility = Visibility.Collapsed;
                DeleteBtn.Visibility = Visibility.Collapsed;
                OrdersBtn.Visibility = Visibility.Collapsed;
                FilterPanel.Visibility = Visibility.Collapsed;
            }
        }

        public void LoadProducts()
        {
            _allTovars.Clear();
            var products = _db.Tovars
                .Include(x => x.IdCategoryNavigation)
                .Include(x => x.IdEdIzmNavigation)
                .Include(x => x.IdProizvodNavigation)
                .Include(x => x.IdPostNavigation)
            .ToList();
            _allTovars = new ObservableCollection<Tovar>(products);
            ApplyFiltress();
        }

        private void ApplyFiltress()
        {
            var query = _allTovars.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(SearchBox.Text))
            {
                string text = SearchBox.Text.ToLower();

                query = query.Where(x =>
                (x.NameTovar != null && x.NameTovar.ToLower().Contains(text)) ||
                (x.Opisanie != null && x.Opisanie.ToLower().Contains(text)) ||
                (x.Articul != null && x.Articul.ToLower().Contains(text)) ||
                (x.IdCategoryNavigation.Category != null && x.IdCategoryNavigation.Category.ToLower().Contains(text)) ||
                    (x.IdProizvodNavigation.Name != null && x.IdProizvodNavigation.Name.ToLower().Contains(text)) ||
                    (x.IdPostNavigation.Name != null && x.IdPostNavigation.Name.ToLower().Contains(text)) ||
                    (x.IdEdIzmNavigation.EdIzm1 != null && x.IdEdIzmNavigation.EdIzm1.ToLower().Contains(text)));
            }
            if (SupplierBox.SelectedItem is Postavshik supplier && supplier.IdPost != 0)
            {
                query = query.Where(x => x.IdPost == supplier.IdPost);
            }

            if (SortBox.SelectedIndex == 1)
            {
                query = query.OrderBy(x => x.KolSklad);
            }
            else if (SortBox.SelectedIndex == 2)
            {
                query = query.OrderByDescending(x => x.KolSklad);
            }
            else
            {
                query = query.OrderBy(x => x.IdTovar);
            }

            ProductsList.ItemsSource = new ObservableCollection<Tovar>(query);
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddEditProductPage(null, _db, LoadProducts));
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsList.SelectedItem is not Tovar product)
            {
                MessageBox.Show("Выберите товар для удаления", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            bool isInOrder = _db.SostavZakazs.Any(x => x.IdTovar == product.IdTovar);

            if (isInOrder)
            {
                MessageBox.Show("Нельзя удалить товар, который есть в заказе", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var result = MessageBox.Show("Удалить выбранный товар?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.No)
            {
                return;
            }

            try
            {
                _db.Tovars.Remove(product);
                _db.SaveChanges();
                LoadProducts();
                MessageBox.Show("Товар удален", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Orders_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new OrdersPage(CurrentUser, _db));
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void ProductsList_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (CurrentUser.IdRole == 1 && ProductsList.SelectedItem is Tovar product)
            {
                NavigationService.Navigate(new AddEditProductPage(product, _db, LoadProducts));
            }


        }


      

        private void Sort_Changed(object sender, SelectionChangedEventArgs e)
        {
            ApplyFiltress();
        }

        private void Filter_Changed(object sender, SelectionChangedEventArgs e)
        {
            ApplyFiltress();
        }

        private void SearchBox_SelectionChanged(object sender, RoutedEventArgs e)
        {
            ApplyFiltress();
        }
    }
}