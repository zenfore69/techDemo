using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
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
using techDemo.Classes;
using techDemo.Model;
using techDemo.Pages;


namespace techDemo.Pages
{
    /// <summary>
    /// Логика взаимодействия для CatalogPage.xaml
    /// </summary>
    public partial class CatalogPage : Page
    {
        public CatalogPage()
        {
            InitializeComponent();
            ApplyRoles();

        
        }

        private void UpdateData() {

            if (ProductsListView == null || TextSearch == null || SortComboBox == null || CmbFilterPostavshiki == null) return;
            

            using(var db = new techDemoEntities())
            {
                var products = db.Товары.ToList();
                int totalCount = products.Count;

                string searchText = TextSearch.Text.ToLower();
                if (!string.IsNullOrEmpty(searchText))
                {
                    products = products.Where(p => 
                    $"{p.Наименование_товара} {p.Артикул} {p.Поставщик} {p.Производитель} {p.Описание_товара}".ToLower().Contains(searchText)).ToList();
                }

                if (SortComboBox.SelectedIndex == 1) products = products.OrderBy(p => p.Кол_во_на_складе).ToList();
                if (SortComboBox.SelectedIndex == 2) products = products.OrderByDescending(p => p.Кол_во_на_складе).ToList();

                if(CmbFilterPostavshiki.SelectedIndex > 0 && CmbFilterPostavshiki.SelectedIndex != null)
                {
                    string selectedPostavshiki = CmbFilterPostavshiki.SelectedItem.ToString();
                    products = products.Where(p => p.Поставщик == selectedPostavshiki).ToList();
                }

                TextCount.Text = $"{totalCount} товаров найдено";
                ProductsListView.ItemsSource = products;
            }
        
        }

        private void ApplyRoles()
        {
            var Role = CurrentUser.Role;
            SortPanel.Visibility = Role == "Гость" ? Visibility.Collapsed : Visibility.Visible;


            
        }

        private void IsVisible_Changed(object sender, DependencyPropertyChangedEventArgs e)
        {

           using (var db = new techDemoEntities())
            {
                var postavshiki = db.Товары.Select(p => p.Поставщик).Distinct().ToList();
                postavshiki.Insert(0, "Все поставщики");
                CmbFilterPostavshiki.ItemsSource = postavshiki;
                CmbFilterPostavshiki.SelectedIndex = 0;
            }
            UpdateData();
        }

        private void AddProductButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddEditProductsPage(null));
        }

        private void OrdersButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new OrdersPage());
        }

        private void FilterProducts(object sender, RoutedEventArgs e) => UpdateData();

        private void EditProduct(object sender, RoutedEventArgs e)
        {
            var Role = CurrentUser.Role;

            if (Role == "Гость") return;
                       
            if (ProductsListView.SelectedItem is Товары selectedProduct)
            {
                NavigationService.Navigate(new AddEditProductsPage(selectedProduct));
            }
        }

        private void DeleteProduct_Click(object sender, RoutedEventArgs e)
        {

            if (CurrentUser.Role == "Гость") return;

            var product = (sender as Button)?.DataContext as Товары;
            if (product == null) return;

            using(var db = new techDemoEntities())
            {
                if(MessageBox.Show($"Вы уверены, что хотите удалить товар '{product.Наименование_товара}'?", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                {
                    var productToDelete = db.Товары.Find(product.Код);
                    if (productToDelete != null)
                    {
                        db.Товары.Remove(productToDelete);
                        db.SaveChanges();
                        UpdateData();
                    }
                }
            }

        }
    }

}
