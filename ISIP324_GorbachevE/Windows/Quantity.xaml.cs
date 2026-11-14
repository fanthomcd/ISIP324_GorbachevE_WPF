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
    /// Логика взаимодействия для Quantity.xaml
    /// </summary>
    public partial class Quantity : Window
    {
        public int SelectedQuantity { get; private set; } = 1;
        public Quantity()
        {
            InitializeComponent();
        }
        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(QuantityBox.Text, out int qt) && qt > 0)
            {
                SelectedQuantity = qt;
                DialogResult = true;
            }
            else
            {
                MessageBox.Show("Введите корректное число больше 0!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
