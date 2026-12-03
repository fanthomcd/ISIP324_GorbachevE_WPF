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

            TypeCB.SelectedIndex = 8;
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
            TypeCB.SelectedIndex = 8;
            UpdateLists();
        }

        private void TypeCB_SelectionChanged(object sender, SelectionChangedEventArgs e) { UpdateLists(); }
        private void ManufacturerCB_SelectionChanged(object sender, SelectionChangedEventArgs e) { UpdateLists(); }
        private void SearchBTN_Click(object sender, RoutedEventArgs e) => UpdateLists();

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            if (btn?.Tag == null) return;

            int partId = Convert.ToInt32(btn.Tag);
            basepart_ np = Core.Context.basepart_.FirstOrDefault(x => x.id == partId);
            if (np == null) return;

            var cp = Core.Context.basepart_.Where(x => sborka.Contains(x.id)).ToList();

            if (sborka.Contains(np.id))
            {
                MessageBox.Show("Tebe ono vtoroi raz zachem?", "De", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (np.parttypeid != 8 && cp.Any(x => x.parttypeid == np.parttypeid))
            {
                MessageBox.Show($"«{np.parttype_.name}» uje est. Dva tebe ne nado.", "Bil", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Проверка совместимости со всеми уже добавленными деталями
            string error = CheckCompatibility(np, cp);
            if (error != null)
            {
                MessageBox.Show(error, "INCOMPATIBLE!!!!!!", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            sborka.Add(np.id);
            redrawSborka();
        }

        private string CheckCompatibility(basepart_ newPart, List<basepart_> currentParts)
        {
            var cpu = newPart.cpu_ ?? currentParts.FirstOrDefault(x => x.cpu_ != null)?.cpu_;
            var mb = newPart.motherboard_ ?? currentParts.FirstOrDefault(x => x.motherboard_ != null)?.motherboard_;
            var cooler = newPart.processorcooler_ ?? currentParts.FirstOrDefault(x => x.processorcooler_ != null)?.processorcooler_;
            var pcCase = newPart.case_ ?? currentParts.FirstOrDefault(x => x.case_ != null)?.case_;
            var ram = newPart.ram_ ?? currentParts.FirstOrDefault(x => x.ram_ != null)?.ram_;
            var gpu = newPart.gpu_ ?? currentParts.FirstOrDefault(x => x.gpu_ != null)?.gpu_;
            var psu = newPart.powersupply_ ?? currentParts.FirstOrDefault(x => x.powersupply_ != null)?.powersupply_;

            if (cpu != null && mb != null && cpu.socketid != mb.socketid)
                return $"Processor socket ({cpu.socket_.name}) ne fits mama({mb.socket_.name})!";

            if (cooler != null)
            {
                var coolerSocketIds = cooler.socketprocessorcooler_.Select(s => s.socketid).ToList();
                if (cpu != null && !coolerSocketIds.Contains(cpu.socketid))
                    return $"Culer ne podhodit k proc ({cpu.socket_.name})!";
                if (mb != null && !coolerSocketIds.Contains(mb.socketid))
                    return $"Culer ne podhodit k mame ({mb.socket_.name})!";
            }

            if (mb != null && pcCase != null)
            {
                var supportedFormFactors = pcCase.boardformfactorcase_.Select(f => f.formfactorid).ToList();
                if (!supportedFormFactors.Contains(mb.formfactorid))
                    return $"Mama v korpus ne pomestitsya ({mb.formfactor_.name})!";
            }

            if (mb != null && ram != null && mb.memorytypeid != ram.memorytypeid)
                return $"RAM type ({ram.memorytype_.name}) ne podhodit k mame s tipom {mb.memorytype_.name}!";

            if (psu != null && gpu != null && gpu.recommendpower.HasValue && psu.power < gpu.recommendpower.Value)
                return $"PSU ({psu.power} Вт) ne potyanet viduhu (min {gpu.recommendpower.Value} Vatt)!";

            return null;
        }

        private void Remove_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            if (btn?.Tag == null) return;

            int partId = Convert.ToInt32(btn.Tag);
            sborka.Remove(partId);
            redrawSborka();
        }

        private void redrawSborka()
        {
            var selectedParts = Core.Context.basepart_.Where(b => sborka.Contains(b.id)).ToList();
            ItogoLB.ItemsSource = selectedParts;

            decimal total = selectedParts.Sum(x => x.price);
            Itog.Text = $"ИТОГО: {total:N0} ₽";
        }

        private void SaveSborkaBTN_Click(object sender, RoutedEventArgs e)
        {
            if (sborka.Count == 0)
            {
                MessageBox.Show("Nothing to save.", "Empty!", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string assemblyName = AssemblyNameTBX.Text.Trim();
            string authorName = AuthorTBX.Text.Trim();

            if (string.IsNullOrWhiteSpace(assemblyName) || string.IsNullOrWhiteSpace(authorName))
            {
                MessageBox.Show("Ti kto? Chto za sborka?", "KtotoChtoto", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var newAssembly = new assembly_
            {
                name = assemblyName,
                author = authorName
            };

            Core.Context.assembly_.Add(newAssembly);
            Core.Context.SaveChanges();

            foreach (int partId in sborka)
            {
                Core.Context.partassembly_.Add(new partassembly_
                {
                    assemblyid = newAssembly.id,
                    partid = partId
                });
            }

            Core.Context.SaveChanges();

            MessageBox.Show("Doog boj! Molodets!", "Fuuuuh srabotalo", MessageBoxButton.OK, MessageBoxImage.Information);

            sborka.Clear();
            AssemblyNameTBX.Text = string.Empty;
            AuthorTBX.Text = string.Empty;
            redrawSborka();
        }
    }
}