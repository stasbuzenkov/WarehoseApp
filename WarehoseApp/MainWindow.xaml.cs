using System.Windows.Controls;
using System.Windows;
using WarehouseApp.ViewModels;

namespace WarehouseApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        
        private void DataGrid_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
            
            Dispatcher.BeginInvoke(new System.Action(() =>
            {
                if (DataContext is WarehouseViewModel vm)
                {
                    vm.SaveChangesToDb(); 
                }
            }));
        }
    }
}