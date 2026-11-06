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
    /// Логика взаимодействия для Credit.xaml
    /// </summary>
    public partial class Credit : Page
    {
        private Car car;
        int total;

        public Credit(Car car)
        {
            InitializeComponent();
            this.car = car;
            total = this.car.TotalPrice;
            this.Loaded += Credit_Loaded;
        }
        //<TextBlock x:Name="PercentTB" Text="Процент первоначального взноса: __%" Style="{StaticResource BTBlS}"/>
        //<TextBlock x:Name="MonthTB" Text="На __ мес." Style="{StaticResource BTBlS}"/>
        //<TextBlock x:Name="FirstPayment" Text="Первый взнос: __ руб." Style="{StaticResource BTBlS}"/>
        //<TextBlock x:Name="TotalPayment" Text="Всего вы взяли: __ руб." Style="{StaticResource BTBlS}"/>
        //<TextBlock x:Name="MonthlyPayment" Text="В месяц: __ руб." Style="{StaticResource BTBlS}"/>
        private void Credit_Loaded(object sender, RoutedEventArgs e)
        {

        }

        private void PercentSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            Slider PS = sender as Slider;
            PercentTB.Text = $"Процент первоначального взноса: {PS.Value}%";
        }

        private void MonthSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {

        }
    }
}
