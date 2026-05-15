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

namespace techDemo.Pages
{
    /// <summary>
    /// Логика взаимодействия для OrdersPage.xaml
    /// </summary>
    public partial class OrdersPage : Page
    {
        public OrdersPage()
        {
            InitializeComponent();
        }
        private void Is_VisibleChanched(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (Visibility == Visibility.Visible)
            {
                using (var db = new techDemoEntities())
                {
                    var orders = db.СоставЗаказа.Include("Заказы").Include("Товары").Include("Заказы.Пользователи").Include("Заказы.ПунктыВыдачи").ToList();
                    OrdersDataGrid.ItemsSource = orders;
                }
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var order = (sender as Button).DataContext as СоставЗаказа;
            if (order == null) return;

            using (var db = new techDemoEntities())
            {
                if (MessageBox.Show($"Вы уверены, что хотите удалить товар '{order.Заказы.Номер_заказа}'?", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                {
                    var orderToDelete = db.СоставЗаказа.FirstOrDefault(o => o.Код == order.Код);
                    db.СоставЗаказа.Remove(orderToDelete);
                    db.SaveChanges();
                    Is_VisibleChanched(null, new DependencyPropertyChangedEventArgs());
                }
            }
        }

        private void BtnAddOrder_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddEditOrderPage(null));
        }

        // Обработчик кнопки "Редакт." внутри строки таблицы
        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            var orderItem = (sender as Button).DataContext as СоставЗаказа;
            if (orderItem == null) return;

            NavigationService.Navigate(new AddEditOrderPage(orderItem));
        }
    }
}
