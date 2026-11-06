using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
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
    /// Логика взаимодействия для Additional.xaml
    /// </summary>
    public partial class Additional : Page
    {
        Car car;
        public Additional(Car car)
        {
            InitializeComponent();
            this.car = car;
        }
        private void C_Checked(object sender, RoutedEventArgs e)
        {
            RadioButton C = sender as RadioButton;
            if (C.Name == "C1") { car.TotalPrice += 100; }
            if (C.Name == "C2") { car.TotalPrice += 200; }
            if (C.Name == "C3") { car.TotalPrice += 300; }
            if (C.Name == "C4") { car.TotalPrice += 400; }
            if (C.Name == "C5") { car.TotalPrice += 500; }
            car.Color = C.Content.ToString();
        }
        private void C_Unchecked(object sender, RoutedEventArgs e)
        {
            RadioButton C = sender as RadioButton;
            if (C.Name == "M1") { car.TotalPrice -= 100; car.Model = null; }
            if (C.Name == "M2") { car.TotalPrice -= 200; car.Model = null; }
            if (C.Name == "M3") { car.TotalPrice -= 300; car.Model = null; }
            if (C.Name == "M4") { car.TotalPrice -= 400; car.Model = null; }
            if (C.Name == "M5") { car.TotalPrice -= 500; car.Model = null; }
        }

        private void A_Checked(object sender, RoutedEventArgs e)
        {
            CheckBox A = sender as CheckBox;
            if (A.Name == "A1") { car.TotalPrice += 100; car.Additionals.Add(A.Content.ToString()); }
            if (A.Name == "A2") { car.TotalPrice += 200; car.Additionals.Add(A.Content.ToString()); }
            if (A.Name == "A3") { car.TotalPrice += 300; car.Additionals.Add(A.Content.ToString()); }
            if (A.Name == "A4") { car.TotalPrice += 400; car.Additionals.Add(A.Content.ToString()); }
            if (A.Name == "A5") { car.TotalPrice += 500; car.Additionals.Add(A.Content.ToString()); }
        }
        private void A_Unchecked(object sender, RoutedEventArgs e)
        {
            CheckBox A = sender as CheckBox;
            if (A.Name == "A1") { car.TotalPrice -= 100; car.Additionals.Remove(A.Content.ToString()); }
            if (A.Name == "A2") { car.TotalPrice -= 200; car.Additionals.Remove(A.Content.ToString()); }
            if (A.Name == "A3") { car.TotalPrice -= 300; car.Additionals.Remove(A.Content.ToString()); }
            if (A.Name == "A4") { car.TotalPrice -= 400; car.Additionals.Remove(A.Content.ToString()); }
            if (A.Name == "A5") { car.TotalPrice -= 500; car.Additionals.Remove(A.Content.ToString()); }
        }
    }
}
