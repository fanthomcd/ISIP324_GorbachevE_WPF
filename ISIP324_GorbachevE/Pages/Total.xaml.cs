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

namespace ISIP324_GorbachevE.Pages
{
    /// <summary>
    /// Логика взаимодействия для Total.xaml
    /// </summary>
    public partial class Total : Page
    {
        Car car;
        public Total(Car car)
        {
            InitializeComponent();
            this.car = car;
            this.Loaded += Total_Loaded;
        }

        private void Total_Loaded(object sender, RoutedEventArgs e)
        {
            TotalText.Text = car.TotalPrice.ToString() + " ";
            Model.Text = $"Модель: {car.Model};";
            Engine.Text = $"Двигатель: {car.Engine};";
            Color.Text = $"Цвет: {car.Color};";
            string adds = "";
            if (car.Additionals != null) foreach (string a in car.Additionals) adds += a + "; ";
            adds.Trim(new char[] { ';', ' ' });
            Additionals.Text = $"Дополнительные опции: {adds};";
        }
    }
}
