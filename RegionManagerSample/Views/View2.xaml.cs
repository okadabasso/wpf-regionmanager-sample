using System.Windows.Controls;
using RegionManagerSample.ViewModels;

namespace RegionManagerSample.Views
{
    /// <summary>
    /// Interaction logic for View2.xaml
    /// </summary>
    public partial class View2 : UserControl
    {
        public View2(View2ViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}