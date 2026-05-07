using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using P.Models;

namespace P.Pages
{
    public partial class AddEditProductPage : Page
    {
        private readonly Day6RubForContext _db;
        private readonly Tovar _editingProduct;
        private readonly Action _onSaved;

        public string Title => _editingProduct == null ? "Добавление товара" : "Редактирование товара";

        public AddEditProductPage(Tovar product, Day6RubForContext db, Action onSaved)
        {
            InitializeComponent();
            _db = db;
            _editingProduct = product;
            _onSaved = onSaved;
            DataContext = this;

            LoadComboBoxes();

            if (product != null)
                LoadProductData();
        }

        private void LoadComboBoxes()
        {
            CategoryBox.ItemsSource = _db.Categoties.ToList();
            ProizvodBox.ItemsSource = _db.Proizvoditels.ToList();
            PostavshikBox.ItemsSource = _db.Postavshiks.ToList();
        }

        private void LoadProductData()
        {
            NameBox.Text = _editingProduct.NameTovar;
            OpisanieBox.Text = _editingProduct.Opisanie;
            MoneyBox.Text = _editingProduct.Money.ToString();
            KolSkladBox.Text = _editingProduct.KolSklad.ToString();
            SaleBox.Text = _editingProduct.Sale.ToString();
            CategoryBox.SelectedValue = _editingProduct.IdCategory;
            ProizvodBox.SelectedValue = _editingProduct.IdProizvod;
            PostavshikBox.SelectedValue = _editingProduct.IdPost;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Валидация
                if (string.IsNullOrWhiteSpace(NameBox.Text))
                { MessageBox.Show("Введите наименование"); return; }

                if (!decimal.TryParse(MoneyBox.Text, out decimal price) || price < 0)
                { MessageBox.Show("Введите корректную цену"); return; }

                if (!int.TryParse(KolSkladBox.Text, out int stock) || stock < 0)
                { MessageBox.Show("Введите корректное количество"); return; }

                if (!int.TryParse(SaleBox.Text, out int sale) || sale < 0 || sale > 100)
                { MessageBox.Show("Скидка от 0 до 100"); return; }

                if (_editingProduct == null)
                {
                    var newProduct = new Tovar
                    {
                        NameTovar = NameBox.Text,
                        Opisanie = OpisanieBox.Text,
                        Money = price,
                        KolSklad = stock,
                        Sale = sale,
                        Articul = "ART" + DateTime.Now.Ticks,
                        Fhoto = "picture.png",
                        IdCategory = ((Categoty)CategoryBox.SelectedItem).IdCategory,
                        IdProizvod = ((Proizvoditel)ProizvodBox.SelectedItem).IdProizvod,
                        IdPost = ((Postavshik)PostavshikBox.SelectedItem).IdPost,
                        IdEdIzm = 1
                    };
                    _db.Tovars.Add(newProduct);
                }
                else
                {
                    _editingProduct.NameTovar = NameBox.Text;
                    _editingProduct.Opisanie = OpisanieBox.Text;
                    _editingProduct.Money = price;
                    _editingProduct.KolSklad = stock;
                    _editingProduct.Sale = sale;
                    _editingProduct.IdCategory = ((Categoty)CategoryBox.SelectedItem).IdCategory;
                    _editingProduct.IdProizvod = ((Proizvoditel)ProizvodBox.SelectedItem).IdProizvod;
                    _editingProduct.IdPost = ((Postavshik)PostavshikBox.SelectedItem).IdPost;
                }

                _db.SaveChanges();
                MessageBox.Show("Сохранено");
                _onSaved?.Invoke();
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}