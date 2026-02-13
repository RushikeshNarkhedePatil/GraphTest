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

namespace GraphTest
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            var viewModel = new MainViewModel();
            
            // To change the number of graphs dynamically, set NumberOfGraphs property:
            // viewModel.NumberOfGraphs = 10; // Example: Show 10 graphs instead of default 8
            
            // To change the number of records (default is 10-50):
            // viewModel.MinRecords = 15;
            // viewModel.MaxRecords = 30;
            
            DataContext = viewModel;
        }
    }
}
