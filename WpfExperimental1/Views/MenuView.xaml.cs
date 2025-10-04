using System.Windows.Controls;
using WpfExperimental1.ViewModels;

namespace WpfExperimental1.Views;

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