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
        double total;
        double totalsum;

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
            total = car.TotalPrice;
        }

        private void PercentSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (PercentTB == null || FirstPayment == null || TotalPayment == null) return;
            Slider PS = sender as Slider;
            PercentTB.Text = $"Процент первоначального взноса: {PS.Value}%";
            FirstPayment.Text = $"Первый взнос: {total * PS.Value / 100} руб.";
            totalsum = total * (100 - PS.Value) / 100;
            TotalPayment.Text = $"Всего вы взяли: {totalsum} руб.";
        }

        private void MonthSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (MonthlyPayment == null || MonthTB == null) return;
            Slider MS = sender as Slider;
            MonthTB.Text = $"На {MS.Value} мес.";
            MonthlyPayment.Text = $"В месяц: {totalsum / MS.Value} руб.";

        }
    }
}
