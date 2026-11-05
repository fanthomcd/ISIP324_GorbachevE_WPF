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
        string Model;
        string Engine;
        string Color;
        string[] Additionals;
        public Car() { }
    }
    public partial class MainWindow : Window
    {
        Car car = new Car();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Forward_Click(object sender, RoutedEventArgs e)
        {
            if (Frame.Content is Additional additional) { Frame.Navigate(new Total(car)); }
            if (Frame.Content is Credit credit) { Frame.Navigate(new Form(car)); }
            if (Frame.Content is Engine engine) { Frame.Navigate(new Additional(car)); }
            if (Frame.Content is Total total) { Frame.Navigate(new Credit(car)); }
            if (ProgressBar.Value == 4) { Forward.Visibility = Visibility.Collapsed; }
            if (ProgressBar.Value < 5) { ProgressBar.Value += 1; Progress.Text = $"{ProgressBar.Value}/5"; }
            Back.Visibility = Frame.CanGoBack ? Visibility.Visible : Visibility.Collapsed;
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            Frame.GoBack();
            Back.Visibility = Frame.CanGoBack ? Visibility.Visible : Visibility.Collapsed;
            if (ProgressBar.Value > 1) { ProgressBar.Value -= 1; Progress.Text = $"{ProgressBar.Value}/5"; Forward.Visibility = Visibility.Visible; }
        }
    }
}
