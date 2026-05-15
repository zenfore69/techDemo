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
using techDemo.Model;
using techDemo.Pages;
using techDemo.Classes;
using System.IO;
using Microsoft.Win32;

namespace techDemo.Pages
{
    /// <summary>
    /// Логика взаимодействия для AddEditProductsPage.xaml
    /// </summary>
    /// 
    public partial class AddEditProductsPage : Page
    {
        private Товары _currentProduct;
        private bool _isEditMode = false;
        private string _newPhotoPath = null;
        public AddEditProductsPage(Товары product)
        {
            InitializeComponent();
            _currentProduct = product ?? new Товары();


            if (product != null)
            {
                _isEditMode = true;
                TextArticul.Text = _currentProduct.Артикул;
                TextName.Text = _currentProduct.Наименование_товара;
                TextUnit.Text = _currentProduct.Единица_измерения;
                TextSupplier.Text = _currentProduct.Поставщик;
                TextManufacturer.Text = _currentProduct.Производитель;
                TextCategory.Text = _currentProduct.Категория_товара;
                TextPrice.Text = _currentProduct.Цена?.ToString();
                TextDiscount.Text = _currentProduct.Действующая_скидка?.ToString();
                TextStock.Text = _currentProduct.Кол_во_на_складе?.ToString();
                TextDescription.Text = _currentProduct.Описание_товара;
                
            }
        }

        private void BtnSaveClick(object sender, RoutedEventArgs e)
        {
            using (var db = new techDemoEntities())
            {
                Товары ProductToSave = _currentProduct.Артикул == null ? new Товары() : db.Товары.First(p => p.Артикул == _currentProduct.Артикул);
                ProductToSave.Артикул = TextArticul.Text;
                ProductToSave.Наименование_товара = TextName.Text;
                ProductToSave.Единица_измерения = TextUnit.Text;
                ProductToSave.Поставщик = TextSupplier.Text;
                ProductToSave.Производитель = TextManufacturer.Text;
                ProductToSave.Категория_товара = TextCategory.Text;
                ProductToSave.Цена = short.TryParse(TextPrice.Text, out short price) ? price : (short?)null;
                ProductToSave.Действующая_скидка = byte.TryParse(TextDiscount.Text, out byte discount) ? discount : (byte?)null;
                ProductToSave.Кол_во_на_складе = byte.TryParse(TextStock.Text, out byte stock) ? stock : (byte?)null;
                ProductToSave.Описание_товара = TextDescription.Text;
                

                if (_newPhotoPath != null)
                {
                    string filename = System.IO.Path.GetFileName(_newPhotoPath);

                    ProductToSave.Фото = filename;
                }


                if (!_isEditMode)
                {
                    db.Товары.Add(ProductToSave);
                }

                db.SaveChanges();

                NavigationService.Navigate(new CatalogPage());
            }

        }

        private void BtnSelectPhotoClick(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
            };

            if (openFileDialog.ShowDialog() == true)
            {
                var image = new BitmapImage(new Uri(openFileDialog.FileName));
                _newPhotoPath = openFileDialog.FileName;
                ProductImage.Source = image;
            }
        }
    }
}
