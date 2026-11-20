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
    /// Логика взаимодействия для RegisterWindow.xaml
    /// </summary>
    public partial class RegisterWindow : Window
    {
        public User u { get; set; } = null;
        private bool check() { 
            return FullNameBox.Text != null && (EmailBox.Text != null && EmailBox.Text.Contains('@') && EmailBox.Text.Contains('.')) && PasswordBox.Text != null && LoginBox.Text != null; 
        }
        public RegisterWindow()
        {
            InitializeComponent();
        }
        
        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            User us = new User();
            if (check())
            {
                us.Email = EmailBox.Text;
                us.FullName = FullNameBox.Text;
                us.Login = LoginBox.Text;
                us.PasswordHash = PasswordBox.Text;
                us.RegistrationDate = DateTime.Now;
                Core.Context.User.Add(us);
                Core.Context.SaveChanges();
                u = us;
                DialogResult = true;
            }
        }

        private void OnTBXTextChanged(object sender, TextChangedEventArgs e)
        {
            RegisterBTN.IsEnabled = check();
        }
    }
}
