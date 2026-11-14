using ISIP324_GorbachevE.Pages;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Security.Policy;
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

namespace ISIP324_GorbachevE
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public class Car
    {
        public string Model;
        public string Engine;
        public string Color;
        public List<string> Additionals = new List<string>();
        public uint CreditMonths;
        public double CreditFirstPayment;
        public double CreditTotal;
        public int TotalPrice = 0;
        public Car() { }
    }
    public partial class MainWindow : Window
    {
        Car car = new Car();
        Cart cartPage;
        Pages.Order orderPage;
        Tovari tovariPage;

        public MainWindow()
        {
            InitializeComponent();
            cartPage = new Cart();
            orderPage = new Pages.Order();
            tovariPage = new Tovari();
            TovariBTN_Click(null, null);
        }

        private void CartBTN_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(cartPage);
        }

        private void OrderBTN_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(orderPage);

        }

        private void TovariBTN_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(tovariPage);

        }
    }
}
