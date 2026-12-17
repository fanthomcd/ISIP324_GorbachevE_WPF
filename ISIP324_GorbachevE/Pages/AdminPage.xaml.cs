using ISIP324_GorbachevE.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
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

namespace ISIP324_GorbachevE.Pages
{
    public partial class AdminPage : Page
    {
        private int? selectedUserId;

        public AdminPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            if (!Core.IsAdmin)
            {
                MessageBox.Show("Доступно только для администратора.");
                if (NavigationService != null && NavigationService.CanGoBack)
                    NavigationService.GoBack();
                return;
            }

            LoadData();
        }

        private void LoadData()
        {
            Core.Context = new CosmicLodgeDatabaseEntities();

            var roles = Core.Context.Set<Role>().OrderBy(r => r.Id).ToList();
            RoleCB.ItemsSource = roles;
            RoleCB.SelectedIndex = 0;

            var users = Core.Context.Set<User>().OrderBy(u => u.Id).ToList();
            UsersDG.ItemsSource = users.Select(u => new UserView
            {
                Source = u,
                RoleName = roles.FirstOrDefault(r => r.Id == u.RoleId)?.Name
            }).ToList();

            selectedUserId = null;
            FreezeBTN.Content = "Заморозить";
        }

        private void UsersDG_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var view = UsersDG.SelectedItem as UserView;
            if (view == null) return;

            var u = view.Source;
            selectedUserId = u.Id;
            FullNameTBX.Text = u.FullName;
            PhoneTBX.Text = u.Phone;
            LoginTBX.Text = u.Login;
            PasswordTBX.Text = u.Password;
            RoleCB.SelectedValue = u.RoleId;
            FreezeBTN.Content = u.IsFrozen ? "Разморозить" : "Заморозить";
        }

        private void AddUserBTN_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FullNameTBX.Text) ||
                string.IsNullOrWhiteSpace(PhoneTBX.Text) ||
                string.IsNullOrWhiteSpace(LoginTBX.Text) ||
                string.IsNullOrWhiteSpace(PasswordTBX.Text) ||
                RoleCB.SelectedValue == null)
            {
                MessageBox.Show("Заполните все поля.");
                return;
            }

            string login = LoginTBX.Text.Trim();
            if (Core.Context.Set<User>().Any(u => u.Login == login))
            {
                MessageBox.Show("Пользователь с таким логином уже существует.");
                return;
            }

            try
            {
                Core.Context.Set<User>().Add(new User
                {
                    FullName = FullNameTBX.Text.Trim(),
                    Phone = PhoneTBX.Text.Trim(),
                    Login = login,
                    Password = PasswordTBX.Text.Trim(),
                    RoleId = (int)RoleCB.SelectedValue,
                    IsFrozen = false
                });
                Core.Context.SaveChanges();

                MessageBox.Show("Пользователь добавлен!");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при добавлении: " + ex.Message);
            }
        }

        private void EditUserBTN_Click(object sender, RoutedEventArgs e)
        {
            int? id = (UsersDG.SelectedItem as UserView)?.Id ?? selectedUserId;
            if (id == null || RoleCB.SelectedValue == null)
            {
                MessageBox.Show("Выберите пользователя.");
                return;
            }

            if (string.IsNullOrWhiteSpace(FullNameTBX.Text) ||
                string.IsNullOrWhiteSpace(PhoneTBX.Text) ||
                string.IsNullOrWhiteSpace(LoginTBX.Text) ||
                string.IsNullOrWhiteSpace(PasswordTBX.Text))
            {
                MessageBox.Show("Заполните все поля.");
                return;
            }

            string login = LoginTBX.Text.Trim();
            if (Core.Context.Set<User>().Any(x => x.Login == login && x.Id != id.Value))
            {
                MessageBox.Show("Такой логин уже занят.");
                return;
            }

            try
            {
                var u = Core.Context.Set<User>().FirstOrDefault(x => x.Id == id.Value);
                if (u == null) return;

                int newRoleId = (int)RoleCB.SelectedValue;
                var newRole = Core.Context.Set<Role>().FirstOrDefault(r => r.Id == newRoleId);

                u.FullName = FullNameTBX.Text.Trim();
                u.Phone = PhoneTBX.Text.Trim();
                u.Login = login;
                u.Password = PasswordTBX.Text.Trim();
                u.RoleId = newRoleId;
                u.Role = newRole;

                Core.Context.Entry(u).State = EntityState.Modified;
                Core.Context.SaveChanges();

                if (Core.CurrentUser != null && Core.CurrentUser.Id == u.Id)
                    Core.CurrentUser = u;

                MessageBox.Show("Данные пользователя обновлены!");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message);
            }
        }

        private void ToggleFreezeBTN_Click(object sender, RoutedEventArgs e)
        {
            int? id = (UsersDG.SelectedItem as UserView)?.Id ?? selectedUserId;
            if (id == null)
            {
                MessageBox.Show("Выберите пользователя.");
                return;
            }

            if (Core.CurrentUser != null && id.Value == Core.CurrentUser.Id)
            {
                MessageBox.Show("Нельзя заморозить самого себя.");
                return;
            }

            var u = Core.Context.Set<User>().FirstOrDefault(x => x.Id == id.Value);
            if (u == null) return;

            u.IsFrozen = !u.IsFrozen;
            Core.Context.Entry(u).State = EntityState.Modified;
            Core.Context.SaveChanges();
            LoadData();
        }

        private void DeleteUserBTN_Click(object sender, RoutedEventArgs e)
        {
            int? id = (UsersDG.SelectedItem as UserView)?.Id ?? selectedUserId;
            if (id == null)
            {
                MessageBox.Show("Выберите пользователя.");
                return;
            }

            if (Core.CurrentUser != null && id.Value == Core.CurrentUser.Id)
            {
                MessageBox.Show("Нельзя удалить самого себя.");
                return;
            }

            var u = Core.Context.Set<User>().FirstOrDefault(x => x.Id == id.Value);
            if (u == null) return;

            try
            {
                Core.Context.Set<User>().Remove(u);
                Core.Context.SaveChanges();
                LoadData();
            }
            catch
            {
                Core.Context.Entry(u).State = EntityState.Unchanged;
                MessageBox.Show("У пользователя есть записи или заказы — удалить нельзя, используйте заморозку.");
            }
        }

        private void BackBTN_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService != null && NavigationService.CanGoBack)
                NavigationService.GoBack();
        }
    }
}