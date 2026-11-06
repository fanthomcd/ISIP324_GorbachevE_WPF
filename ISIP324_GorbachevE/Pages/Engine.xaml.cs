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
    /// Логика взаимодействия для Engine.xaml
    /// </summary>
    public partial class Engine : Page
    {
        private Car car;

        public Engine()
        {
            InitializeComponent();
        }
        public Engine(Car car)
        {
            InitializeComponent();
            this.car = car;
        }

        private void M_Checked(object sender, RoutedEventArgs e)
        {
            RadioButton M = sender as RadioButton;
            if (M.Name == "M1") { car.TotalPrice += 100; car.Model = "M1"; }
            if (M.Name == "M2") { car.TotalPrice += 200; car.Model = "M2"; }
            if (M.Name == "M3") { car.TotalPrice += 300; car.Model = "M3"; }
            if (M.Name == "M4") { car.TotalPrice += 400; car.Model = "M4"; }
            if (M.Name == "M5") { car.TotalPrice += 500; car.Model = "M5"; }
        }
        private void M_Unchecked(object sender, RoutedEventArgs e)
        {
            RadioButton M = sender as RadioButton;
            if (M.Name == "M1") { car.TotalPrice -= 100; car.Model = null; }
            if (M.Name == "M2") { car.TotalPrice -= 200; car.Model = null; }
            if (M.Name == "M3") { car.TotalPrice -= 300; car.Model = null; }
            if (M.Name == "M4") { car.TotalPrice -= 400; car.Model = null; }
            if (M.Name == "M5") { car.TotalPrice -= 500; car.Model = null; }
        }

        private void E_Checked(object sender, RoutedEventArgs e)
        {
            RadioButton E = sender as RadioButton;
            if (E.Name == "E1") { car.TotalPrice += 100; car.Engine = "E1"; }
            if (E.Name == "E2") { car.TotalPrice += 200; car.Engine = "E2"; }
            if (E.Name == "E3") { car.TotalPrice += 300; car.Engine = "E3"; }
            if (E.Name == "E4") { car.TotalPrice += 400; car.Engine = "E4"; }
            if (E.Name == "E5") { car.TotalPrice += 500; car.Engine = "E5"; }
        }
        private void E_Unchecked(object sender, RoutedEventArgs e)
        {
            RadioButton E = sender as RadioButton;
            if (E.Name == "E1") { car.TotalPrice -= 100; car.Engine = null; }
            if (E.Name == "E2") { car.TotalPrice -= 200; car.Engine = null; }
            if (E.Name == "E3") { car.TotalPrice -= 300; car.Engine = null; }
            if (E.Name == "E4") { car.TotalPrice -= 400; car.Engine = null; }
            if (E.Name == "E5") { car.TotalPrice -= 500; car.Engine = null; }
        }
    }
}
