using ISIP324_GorbachevE.Models;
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
namespace ISIP324_GorbachevE.Pages
{
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void EnterBTN_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTBX.Text.Trim();
            string password = PasswordPWB.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль.");
                return;
            }

            User user = Core.Context.Set<User>().FirstOrDefault(u => u.Login == login && u.Password == password);
            if (user == null)
            {
                MessageBox.Show("Неверный логин или пароль.");
                return;
            }

            if (user.IsFrozen)
            {
                MessageBox.Show("Ваш аккаунт заморожен. Обратитесь к администратору.");
                return;
            }

            LoginUser(user);
        }

        private void RegisterBTN_Click(object sender, RoutedEventArgs e)
        {
            string fullName = RegFullNameTBX.Text.Trim();
            string phone = RegPhoneTBX.Text.Trim();
            string login = RegLoginTBX.Text.Trim();
            string password = RegPasswordPWB.Password;

            if (string.IsNullOrEmpty(fullName) ||
                string.IsNullOrEmpty(phone) ||
                string.IsNullOrEmpty(login) ||
                string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Заполните все поля.");
                return;
            }

            if (Core.Context.Set<User>().Any(u => u.Login == login))
            {
                MessageBox.Show("Пользователь с таким логином уже существует.");
                return;
            }

            User newUser = new User
            {
                FullName = fullName,
                Phone = phone,
                Login = login,
                Password = password,
                RoleId = 1, // Клиент
                IsFrozen = false
            };

            Core.Context.Set<User>().Add(newUser);
            Core.Context.SaveChanges();

            MessageBox.Show("Аккаунт создан! Выполнен вход.");
            LoginUser(newUser);
        }

        private void LoginUser(User user)
        {
            Core.CurrentUser = user;
            Core.Cart.Clear();

            if (Core.IsMaster) NavigationService.Navigate(new MasterPage());
            else if (Core.IsManager) NavigationService.Navigate(new ManagerPage());
            else if (Core.IsAdmin) NavigationService.Navigate(new AdminPage());
            else NavigationService.Navigate(new StartPage());
        }

        private void BackBTN_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService != null && NavigationService.CanGoBack)
                NavigationService.GoBack();
        }
    }
}