using ScottPlot;
using ScottPlotBarPlot.Entities;
using System.Net.Http;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Newtonsoft.Json;
using ScottPlot.NamedColors;

namespace ScottPlotBarPlot;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void Button_Click(object sender, RoutedEventArgs e)
    {
        MainFrame.Navigate(new pages.dashboard());
    }

    private void Button_Click_1(object sender, RoutedEventArgs e)
    {
        MainFrame.Navigate(new pages.authorization());
    }
}