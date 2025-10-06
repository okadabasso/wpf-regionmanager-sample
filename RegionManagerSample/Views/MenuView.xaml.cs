using System.Windows.Controls;
using RegionManagerSample.ViewModels;

namespace RegionManagerSample.Views;

/// <summary>
/// MenuView.xaml の相互作用ロジック
/// </summary>
public partial class MenuView : UserControl
{
    public MenuView(MenuViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}