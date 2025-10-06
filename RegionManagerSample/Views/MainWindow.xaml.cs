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
using Microsoft.Extensions.DependencyInjection;
using RegionManagerSample.ViewModels;
using RegionManagerSample.Shared.UI.Navigation;
namespace RegionManagerSample.Views
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly IRegionManager _regionManager;

        public MainWindow(MainWindowViewModel viewModel, IRegionManager regionManager)
        {
            InitializeComponent();
            DataContext = viewModel;
            _regionManager = regionManager;

            // RegionManagerをDockPanelに直接設定
            var dockPanel = (DockPanel)Content;
            RegionManagerAttachedProperties.SetRegionManager(dockPanel, regionManager);

            // Loadedイベントで初期ナビゲーションを実行
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // UIの初期化が完全に終わった後にナビゲーションを実行
            Dispatcher.BeginInvoke(new Action(() =>
            {
                try
                {
                    // MenuViewを初期表示
                    _regionManager.Navigate("MainRegion", typeof(MenuView));
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"MenuViewナビゲーションエラー: {ex.Message}", "エラー");
                }
            }), System.Windows.Threading.DispatcherPriority.Loaded);
        }
    }
}