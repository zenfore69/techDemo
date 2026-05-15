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
using techDemo.Classes;
using techDemo.Pages;
using techDemo.Model;

namespace techDemo.Pages
{
    /// <summary>
    /// Логика взаимодействия для AuthorizationPage.xaml
    /// </summary>
    public partial class AuthorizationPage : Page
    {
        techDemoEntities db = new techDemoEntities();

        public AuthorizationPage()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            LoginTextBox.Text = "admin_sokolov@techno.ru";
            PasswordBox.Password = "adm_pass!23";
            var user = db.Пользователи.FirstOrDefault(u => u.Логин == LoginTextBox.Text && u.Пароль == PasswordBox.Password);

            if (user != null) 
            { 
                CurrentUser.Login = user.Логин;
                CurrentUser.UserName = user.ФИО;
                CurrentUser.Role = user.Роль_сотрудника;
                NavigationService.Navigate(new CatalogPage());
                MessageBox.Show("Вы успешно вошли в систему!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }else
            {
                MessageBox.Show("Неверный логин или пароль. Пожалуйста, попробуйте снова.", "Ошибка авторизации", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }

        private void GuestLoginButton_Click(object sender, RoutedEventArgs e)
        {
            CurrentUser.Login = "Гость";
            CurrentUser.UserName = "Гость";
            CurrentUser.Role = "Гость";
            NavigationService.Navigate(new CatalogPage());
        }
    }
}
