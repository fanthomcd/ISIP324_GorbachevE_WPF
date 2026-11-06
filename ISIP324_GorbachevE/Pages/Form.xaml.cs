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
    /// Логика взаимодействия для Form.xaml
    /// </summary>
    public partial class Form : Page
    {
        private Car car;

        public Form(Car car)
        {
            InitializeComponent();
            this.car = car;

        }

        private void Total_Loaded(object sender, RoutedEventArgs e)
        {
        }

        private void FIOTB_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void PhoneTB_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void PochtaTB_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
    }
}
