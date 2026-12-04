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
    /// Логика взаимодействия для SavedConfigs.xaml
    /// </summary>
    public partial class SavedConfigs : Page
    {
        public SavedConfigs()
        {
            InitializeComponent();
            LoadConfigs();
        }

        public void LoadConfigs()
        {
            ConfigsLB.ItemsSource = Core.Context.assembly_.ToList();
        }
    }
}
