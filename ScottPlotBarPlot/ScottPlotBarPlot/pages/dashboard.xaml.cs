using Newtonsoft.Json;
using ScottPlot;
using ScottPlotBarPlot.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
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

namespace ScottPlotBarPlot.pages
{
    /// <summary>
    /// Логика взаимодействия для dashboard.xaml
    /// </summary>
    public partial class dashboard : Page
    {
        public dashboard()
        {
            InitializeComponent();
            UpdatePlot1();
            UpdatePlot2();
            UpdatePlot3();
        }
        public static List<DateTime> GetDates(int year, int month)
        {
            return Enumerable.Range(1, DateTime.DaysInMonth(year, month))  // Days: 1, 2 ... 31 etc.
                             .Select(day => new DateTime(year, month, day)) // Map each day to a date
                             .ToList(); // Load dates into a list
        }
        public async void UpdatePlot1()
        {
            WpfPlot1.Plot.Clear();
            List<string> names = new();
            List<int> money = new();
            var machines = await GetVendingMachinesInfo();
            foreach (VendingMachine m in machines)
            {
                names.Add(m.Name);
                money.Add(m.Money);
            }
            List<Bar> bars = new List<Bar>();
            for (int i = 0; i < names.Count; i++)
            {
                bars.Add(new Bar
                {
                    Label = names[i],
                    Value = money[i],
                    Position = i
                });
            }
            var bars1 = WpfPlot1.Plot.Add.Bars(bars);
            WpfPlot1.Plot.YLabel("Кол-во денег в автомате");

            WpfPlot1.Plot.Axes.Margins(bottom: 0);
            WpfPlot1.Refresh();
        }
        public async void UpdatePlot2()
        {
            WpfPlot2.Plot.Clear();
            List<VendingMachine> machines = await GetVendingMachinesInfo();
            int activeMachines = 0;
            int unknownMachines = 0;
            int nonActiveMachines = 0;
            foreach (VendingMachine machine in machines)
            {
                switch (machine.Status)
                {
                    case "Active":
                        activeMachines++;
                        break;
                    case "NonActive":
                        nonActiveMachines++;
                        break;
                    case "Unknown":
                        unknownMachines++;
                        break;
                }
            }
            double[] values = { activeMachines, unknownMachines, nonActiveMachines };
            WpfPlot2.Plot.Add.Pie(values);
            WpfPlot2.Plot.Axes.SetLimits(-1.25d, 1.25d, -1.25d, 1.25d);
            WpfPlot2.Plot.HideAxesAndGrid();
            WpfPlot2.Refresh();
        }
        public async void UpdatePlot3()
        {
            WpfPlot3.Plot.Clear();
            List<VendingMachine> machines = await GetVendingMachinesInfo();
            int working = 0;
            int notWorking = 0;
            foreach (VendingMachine machine in machines)
            {
                switch (machine.Status)
                {
                    case "Active":
                        working++;
                        break;
                    case "NonActive":
                        notWorking++;
                        break;
                    case "Unknown":
                        notWorking++;
                        break;
                }
            }
            double[] values = { working, notWorking };
            var radialGauge = WpfPlot3.Plot.Add.RadialGaugePlot(values);
            ScottPlot.Color[] colors = { ScottPlot.Color.FromHex("#9966CC"), ScottPlot.Color.FromHex("#464451") };
            radialGauge.Colors = colors;
            radialGauge.GaugeMode = ScottPlot.RadialGaugeMode.SingleGauge;
            radialGauge.StartingAngle = 180;
            radialGauge.MaximumAngle = 180;
            WpfPlot3.Plot.Axes.SetLimits(-1.25d, 1.25d, -1.25d, 1.25d);
            WpfPlot3.Plot.HideAxesAndGrid();
            WpfPlot3.Refresh();
        }
        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            UpdatePlot1();
        }
        public async Task<List<VendingMachine>> GetVendingMachinesInfo()
        {
            HttpClient client = new HttpClient();
            HttpResponseMessage response = await client.GetAsync("http://localhost:5000/api/VendingMachines/");
            string str = await response.Content.ReadAsStringAsync();
            List<VendingMachine> machines = JsonConvert.DeserializeObject<List<VendingMachine>>(str);

            return machines;
        }

        private async void Button_Click_1(object sender, RoutedEventArgs e)
        {
            UpdatePlot2();
        }

        private async void Button_Click_2(object sender, RoutedEventArgs e)
        {
            UpdatePlot3();
        }
    }
}
