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
using WpfExperimental1.ViewModels;
using WpfExperimental1.Shared.UI.Navigation;
namespace WpfExperimental1.Views
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow(MainWindowViewModel viewModel)
        {
            try
            {
                InitializeComponent();
                DataContext = viewModel;
                
                // Loadedイベントで初期ナビゲーションを実行
                Loaded += MainWindow_Loaded;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"ViewModelの初期化中にエラーが発生しました: {ex.Message}",
                              "初期化エラー",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
                throw; // 重要な初期化エラーなので再スロー
            }
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // ViewModelを取得
            if (DataContext is MainWindowViewModel viewModel)
            {
                // UIの初期化が完全に終わった後にナビゲーションを実行
                Dispatcher.BeginInvoke(new Action(() =>
                {
                    try
                    {
                        // MenuViewを初期表示
                        viewModel.RegionManager.Navigate("MainRegion", typeof(MenuView));
                        viewModel.UpdateNavigationState();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"MenuViewナビゲーションエラー: {ex.Message}", "エラー");
                    }
                }), System.Windows.Threading.DispatcherPriority.Loaded);
            }
        }
    }
}