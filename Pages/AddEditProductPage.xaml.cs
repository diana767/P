using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using System.Windows.Media.Imaging;
using P.Models;

namespace P.Pages
{
    public partial class AddEditProductPage : Page
    {
        private readonly Day6RubForContext _db;
        private readonly Tovar? _product;
        private readonly Action _onSaved;
        private string _photoPath = "picture.png";

        public string Title => _product == null ? "Добавление товара" : "Редактирование товара";

        public AddEditProductPage(Tovar? product, Day6RubForContext db, Action onSaved)
        {
            InitializeComponent();

            _product = product;
            _db = db;
            _onSaved = onSaved;
            DataContext = this;

            LoadComboBoxes();

            if (_product == null)
            {
                IdBox.Text = "Автоматически";
                ShowPhoto(_photoPath);
            }
            else
            {
                LoadProductData();
            }
        }

        private void LoadComboBoxes()
        {
            CategoryBox.ItemsSource = _db.Categoties.ToList();
            ProizvodBox.ItemsSource = _db.Proizvoditels.ToList();
            PostavshikBox.ItemsSource = _db.Postavshiks.ToList();
            EdIzmBox.ItemsSource = _db.EdIzms.ToList();
        }

        private void LoadProductData()
        {
            IdBox.Text = _product!.IdTovar.ToString();
            NameBox.Text = _product.NameTovar;
            OpisanieBox.Text = _product.Opisanie;
            MoneyBox.Text = _product.Money.ToString();
            KolSkladBox.Text = _product.KolSklad.ToString();
            SaleBox.Text = _product.Sale.ToString();
            CategoryBox.SelectedValue = _product.IdCategory;
            ProizvodBox.SelectedValue = _product.IdProizvod;
            PostavshikBox.SelectedValue = _product.IdPost;
            EdIzmBox.SelectedValue = _product.IdEdIzm;
            _photoPath = string.IsNullOrWhiteSpace(_product.Fhoto) ? "picture.png" : _product.Fhoto;
            ShowPhoto(_photoPath);
        }

        private void SelectImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Изображения|*.jpg;*.jpeg;*.png";

            if (dialog.ShowDialog() == true)
            {
                _photoPath = dialog.FileName;
                ShowPhoto(_photoPath);
            }
        }

      

        private void ShowPhoto(string path)
        {
            ProductImage.Source = new BitmapImage(new Uri(path, UriKind.RelativeOrAbsolute));
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text) || !decimal.TryParse(MoneyBox.Text, out decimal money) || money < 0 ||
                !int.TryParse(KolSkladBox.Text, out int count) || count < 0 || !int.TryParse(SaleBox.Text, out int sale) || sale < 0 || sale > 100 ||
                CategoryBox.SelectedItem is not Categoty category || ProizvodBox.SelectedItem is not Proizvoditel proizvod ||
                PostavshikBox.SelectedItem is not Postavshik postavshik || EdIzmBox.SelectedItem is not EdIzm edIzm)
            { MessageBox.Show("Ошибка в данных"); return; }

            try
            {
                Tovar product = _product ?? new Tovar { IdTovar = _db.Tovars.Any() ? _db.Tovars.Max(x => x.IdTovar) + 1 : 1 };
                product.Articul = "ART" + product.IdTovar;
                product.NameTovar = NameBox.Text.Trim();
                product.Opisanie = OpisanieBox.Text.Trim();
                product.Money = money;
                product.KolSklad = count;
                product.Sale = sale;
                product.Fhoto = _photoPath;
                product.IdCategory = category.IdCategory;
                product.IdProizvod = proizvod.IdProizvod;
                product.IdPost = postavshik.IdPost;
                product.IdEdIzm = edIzm.IdEdIzm;
                if (_product == null) _db.Tovars.Add(product);
                _db.SaveChanges();
                MessageBox.Show("Сохранено");
                _onSaved?.Invoke();
                NavigationService.GoBack();
            }
            catch { MessageBox.Show("Ошибка"); }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
