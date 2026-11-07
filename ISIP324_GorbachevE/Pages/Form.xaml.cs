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
using static System.Net.Mime.MediaTypeNames;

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
            this.Loaded += Form_Loaded;
        }

        private void Form_Loaded(object sender, RoutedEventArgs e)
        {
            checking(null, null);
        }
        
        private bool checkCar => car != null && car.Additionals.Count >= 0 && car.Color != null && car.CreditFirstPayment != 0 && car.CreditMonths != 0 && car.CreditTotal != 0 && car.Engine != null;
        private bool check => PochtaTB.Text.Contains("@") && PochtaTB.Text.Contains(".") && FIOTB.Text.Trim().Length > 2 && PhoneTB.Text.Trim().Length > 11;
        private void PhoneTB_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!char.IsDigit(e.Text, e.Text.Length - 1))
            {
                e.Handled = true;
            }
        }
        private void checking(object sender, TextChangedEventArgs e)
        {
            if (check && checkCar) { Send.IsEnabled = true; Warning.Text = "Ладно спасибо ты не гад"; } else {
                Send.IsEnabled = false;
                if (!check) Warning.Text = "Снова вводи нормально гад";
                if (!checkCar) Warning.Text = "вводи car нормально гад";
            }
        }

        private void Send_Click(object sender, RoutedEventArgs e)
        {
            string adds = "";
            if (car.Additionals != null) foreach (string a in car.Additionals) adds += a + "; ";
            MessageBoxResult result = MessageBox.Show(
                $"{FIOTB.Text}, Вы выбрали машину {car.Model} модели, с движком {car.Engine}, цвета {car.Color}, дополнительными параметрами {adds}. Ваш транспортный кредит: первоначальный взнос {car.CreditFirstPayment} рублей, на {car.CreditMonths} мес., {Math.Round(car.CreditTotal/car.CreditMonths)} руб/мес.",
                "Замечательно!",
                MessageBoxButton.OK,
                MessageBoxImage.Information
            );
        }
    }
}
