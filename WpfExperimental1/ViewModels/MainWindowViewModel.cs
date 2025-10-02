using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;

namespace WpfExperimental1.ViewModels;
public partial class MainWindowViewModel : ObservableObject
{
    private readonly ILogger<MainWindowViewModel> _logger;
    
    [ObservableProperty]
    public partial string Title { get; set; } = "Hello, World!";

    public MainWindowViewModel(ILogger<MainWindowViewModel> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    [RelayCommand]
    private void ClickMe()
    {
        try
        {
            Title = "You clicked me!";
            _logger.LogInformation("Title changed to: {Title}", Title);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ClickMeコマンドの実行中にエラーが発生しました");
            
            // UIスレッドで安全にメッセージを表示
            System.Windows.Application.Current?.Dispatcher.Invoke(() =>
            {
                System.Windows.MessageBox.Show($"操作中にエラーが発生しました: {ex.Message}", 
                                             "エラー", 
                                             System.Windows.MessageBoxButton.OK, 
                                             System.Windows.MessageBoxImage.Warning);
            });
        }
    }
}