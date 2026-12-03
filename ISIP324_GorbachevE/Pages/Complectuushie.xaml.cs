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
    /// Логика взаимодействия для Complectuushie.xaml
    /// </summary>
    public partial class Complectuushie : Page
    {
        List<string> tcbr = new List<string>() { "CPU", "GPU", "Коксовыталкиватель", "Мама", "Корпус", "Источник питания", "Кулер", "Накопитель", "Всё подряд" };
        List<string> tcblb = new List<string>() { "CPULB", "GPULB", "RAMLB", "MotherboardLB", "CaseLB", "PowerSupplyLB", "ProcessorCoolerLB", "StorageDeviceLB", "BPLB" };
        List<int> sborka = new List<int>();
        public Complectuushie()
        {
            InitializeComponent();
            TypeCB.ItemsSource = tcbr;
            ManufacturerCB.ItemsSource = Core.Context.manufacturer_.ToList();
            CPULB.ItemsSource = Core.Context.cpu_.ToList();
            GPULB.ItemsSource = Core.Context.gpu_.ToList();
            RAMLB.ItemsSource = Core.Context.ram_.ToList();
            MotherboardLB.ItemsSource = Core.Context.motherboard_.ToList();
            CaseLB.ItemsSource = Core.Context.case_.ToList();
            PowerSupplyLB.ItemsSource = Core.Context.powersupply_.ToList();
            ProcessorCoolerLB.ItemsSource = Core.Context.processorcooler_.ToList();
            StorageDeviceLB.ItemsSource = Core.Context.storagedevice_.ToList();
            BPLB.ItemsSource = Core.Context.basepart_.ToList();
        }
        private void UpdateLists()
        {
            string targetName = (TypeCB.SelectedIndex >= 0 && TypeCB.SelectedIndex < tcblb.Count) ? tcblb[TypeCB.SelectedIndex] : string.Empty;

            foreach (var lb in SVLB.Children.OfType<ListBox>())
            {
                lb.Visibility = (lb.Name == targetName) ? Visibility.Visible : Visibility.Collapsed;
            }

            if (string.IsNullOrEmpty(targetName)) return;

            int? selectedManId = ManufacturerCB.SelectedValue as int?;
            string searchText = SearchTBX.Text.Trim();
            bool hasSearch = !string.IsNullOrWhiteSpace(searchText);

            switch (targetName)
            {
                case "CPULB":
                    var cpus = Core.Context.cpu_.AsQueryable();
                    if (selectedManId != null) cpus = cpus.Where(x => x.basepart_.manufacturerid == selectedManId);
                    if (hasSearch) cpus = cpus.Where(x => x.basepart_.name.Contains(searchText));
                    CPULB.ItemsSource = cpus.ToList();
                    break;

                case "GPULB":
                    var gpus = Core.Context.gpu_.AsQueryable();
                    if (selectedManId != null) gpus = gpus.Where(x => x.basepart_.manufacturerid == selectedManId);
                    if (hasSearch) gpus = gpus.Where(x => x.basepart_.name.Contains(searchText));
                    GPULB.ItemsSource = gpus.ToList();
                    break;

                case "RAMLB":
                    var rams = Core.Context.ram_.AsQueryable();
                    if (selectedManId != null) rams = rams.Where(x => x.basepart_.manufacturerid == selectedManId);
                    if (hasSearch) rams = rams.Where(x => x.basepart_.name.Contains(searchText));
                    RAMLB.ItemsSource = rams.ToList();
                    break;

                case "MotherboardLB":
                    var mbs = Core.Context.motherboard_.AsQueryable();
                    if (selectedManId != null) mbs = mbs.Where(x => x.basepart_.manufacturerid == selectedManId);
                    if (hasSearch) mbs = mbs.Where(x => x.basepart_.name.Contains(searchText));
                    MotherboardLB.ItemsSource = mbs.ToList();
                    break;

                case "CaseLB":
                    var cases = Core.Context.case_.AsQueryable();
                    if (selectedManId != null) cases = cases.Where(x => x.basepart_.manufacturerid == selectedManId);
                    if (hasSearch) cases = cases.Where(x => x.basepart_.name.Contains(searchText));
                    CaseLB.ItemsSource = cases.ToList();
                    break;

                case "PowerSupplyLB":
                    var psus = Core.Context.powersupply_.AsQueryable();
                    if (selectedManId != null) psus = psus.Where(x => x.basepart_.manufacturerid == selectedManId);
                    if (hasSearch) psus = psus.Where(x => x.basepart_.name.Contains(searchText));
                    PowerSupplyLB.ItemsSource = psus.ToList();
                    break;

                case "ProcessorCoolerLB":
                    var coolers = Core.Context.processorcooler_.AsQueryable();
                    if (selectedManId != null) coolers = coolers.Where(x => x.basepart_.manufacturerid == selectedManId);
                    if (hasSearch) coolers = coolers.Where(x => x.basepart_.name.Contains(searchText));
                    ProcessorCoolerLB.ItemsSource = coolers.ToList();
                    break;

                case "StorageDeviceLB":
                    var storages = Core.Context.storagedevice_.AsQueryable();
                    if (selectedManId != null) storages = storages.Where(x => x.basepart_.manufacturerid == selectedManId);
                    if (hasSearch) storages = storages.Where(x => x.basepart_.name.Contains(searchText));
                    StorageDeviceLB.ItemsSource = storages.ToList();
                    break;

                case "BPLB":
                    var bp = Core.Context.basepart_.AsQueryable();
                    if (selectedManId != null) bp = bp.Where(x => x.manufacturerid == selectedManId);
                    if (hasSearch) bp = bp.Where(x => x.name.Contains(searchText));
                    BPLB.ItemsSource = bp.ToList();
                    break;
            }
        }

        private void ClearBTN_Click(object sender, RoutedEventArgs e)
        {
            SearchTBX.Text = string.Empty;
            ManufacturerCB.SelectedIndex = -1;
            TypeCB.SelectedIndex = -1;
            UpdateLists();
        }
        private void TypeCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateLists();
        }

        private void ManufacturerCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateLists();
        }

        private void SearchBTN_Click(object sender, RoutedEventArgs e)
        {
            UpdateLists();
        }


        private void Add_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            var part = btn.DataContext as basepart_;
            if (part == null) return;
            foreach (var chastichka in sborka)
            {
                basepart_ b = Core.Context.basepart_.FirstOrDefault(b => b.id == chastichka);
                if (chastichka == part.id) { MessageBox.Show("Uje est eta hrenya debil", "MBox", MessageBoxButton.OK, MessageBoxImage.Error); return; }
                if (b.chotakoe == part.chotakoe) { MessageBox.Show("Uje est takaya hrenya debil", "MBox", MessageBoxButton.OK, MessageBoxImage.Error); return; }
                bool checkSovmOne = b.cpu_.socket_?.name == part.cpu_.socket_?.name || b.motherboard_.socket_.name == part.motherboard_.socket_.name || b.processorcooler_.fandimension_.name == part.processorcooler_.fandimension_.name;
                if (checkSovmOne) { MessageBox.Show("Ne prohodit pervaya proverka", "MBox", MessageBoxButton.OK, MessageBoxImage.Error); return; }

                bool checkSovmTwo = b.motherboard_.formfactorid == part.case_.boardformfactorcase_.formfactorid;
                if (checkSovmTwo) { MessageBox.Show("Ne prohodit vtoraya proverka", "MBox", MessageBoxButton.OK, MessageBoxImage.Error); return; }
                
                bool checkSovmThree = b.cpu_.socket_?.name == part.cpu_.socket_?.name || b.motherboard_.socket_.name == part.motherboard_.socket_.name || b.processorcooler_.fandimension_.name == part.processorcooler_.fandimension_.name;
                if (checkSovmThree) { MessageBox.Show("Ne prohodit tretya proverka", "MBox", MessageBoxButton.OK, MessageBoxImage.Error); return; }
                
                bool checkSovmFour = b.cpu_.socket_?.name == part.cpu_.socket_?.name || b.motherboard_.socket_.name == part.motherboard_.socket_.name || b.processorcooler_.fandimension_.name == part.processorcooler_.fandimension_.name;
                if (checkSovmFour) { MessageBox.Show("Ne prohodit 4 proverka", "MBox", MessageBoxButton.OK, MessageBoxImage.Error); return; }
            }
            sborka.Add(part.id);
            redrawSborka();
        }
        private void redrawSborka()
        {
            ItogoLB.ItemsSource = Core.Context.basepart_.Where(b => sborka.Contains(b.id)).ToList();
        }
    }
}
