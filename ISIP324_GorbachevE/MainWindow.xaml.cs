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
        Engine enginePage;
        Additional additionalPage;
        Total totalPage;
        Credit creditPage;
        Form formPage;

        public MainWindow()
        {
            InitializeComponent();
            Frame.Navigated += Frame_Navigated;

            enginePage = new Engine(car);
            additionalPage = new Additional(car);
            totalPage = new Total(car);
            creditPage = new Credit(car);
            formPage = new Form(car);

            Frame.Navigate(enginePage);
        }

        private void Forward_Click(object sender, RoutedEventArgs e)
        {
            if (Frame.Content is Engine) { Frame.Navigate(additionalPage); }
            else if (Frame.Content is Additional) { Frame.Navigate(totalPage); }
            else if (Frame.Content is Total) { Frame.Navigate(creditPage); }
            else if (Frame.Content is Credit) { Frame.Navigate(formPage); }

            if (ProgressBar.Value < 5) { ProgressBar.Value += 1; }
            UpdateNavigationUI();
        }

        private void Frame_Navigated(object sender, NavigationEventArgs e)
        {
            UpdateNavigationUI();
        }

        private void UpdateNavigationUI()
        {
            Back.Visibility = Frame.CanGoBack ? Visibility.Visible : Visibility.Collapsed;
            Forward.Visibility = ProgressBar.Value >= 5 ? Visibility.Collapsed : Visibility.Visible;
            Progress.Text = $"{ProgressBar.Value}/5";
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (Frame.CanGoBack)
            {
                Frame.GoBack();
                if (ProgressBar.Value > 1) { ProgressBar.Value -= 1; }
            }
            UpdateNavigationUI();
        }
    }
}
