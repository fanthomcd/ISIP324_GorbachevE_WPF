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
using System.Windows.Shapes;

namespace ISIP324_GorbachevE.Windows
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public string userLogin { get; private set; } = null;
        public LoginWindow()
        {
            InitializeComponent();
        }
        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            User us = Core.Context.User.ToList().FirstOrDefault(u => u.Login == LoginBox.Text);
            if (us != null && us.PasswordHash == PasswordBox.Text)
            {
                userLogin = LoginBox.Text;
                MessageBox.Show($"Добро пожаловать, {us.FullName}!", "Привеееет", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
            }
            else
            {
                MessageBox.Show("Incorrect", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void RegisterBTN_Click(object sender, RoutedEventArgs e)
        {
            RegisterWindow rw = new RegisterWindow();

            if (rw.ShowDialog() == true)
            {
                if (rw.u != null)
                {
                    LoginBox.Text = rw.u.Login;
                    PasswordBox.Text = rw.u.PasswordHash;
                }
            }
        }
    }
}
