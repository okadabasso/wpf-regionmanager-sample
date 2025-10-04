using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using WpfExperimental1.Shared.UI.Navigation;
using WpfExperimental1.Views;

namespace WpfExperimental1.ViewModels;

/// <summary>
/// メニューのViewModel
/// </summary>
public partial class MenuViewModel : ObservableObject, INavigationAware
{
    private readonly IRegionManager _regionManager;
    private readonly ILogger<MenuViewModel> _logger;
    private readonly MainWindowViewModel _mainWindowViewModel;

    public MenuViewModel(IRegionManager regionManager, ILogger<MenuViewModel> logger, MainWindowViewModel mainWindowViewModel)
    {
        _regionManager = regionManager ?? throw new ArgumentNullException(nameof(regionManager));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _mainWindowViewModel = mainWindowViewModel ?? throw new ArgumentNullException(nameof(mainWindowViewModel));
    }

    [RelayCommand]
    private void NavigateToHome()
    {
        try
        {
            _regionManager.Navigate("MainRegion", typeof(View1));
            _mainWindowViewModel.UpdateNavigationState();
            _logger.LogInformation("ホームビュー(View1)にナビゲートしました");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ホームビューへのナビゲーションでエラーが発生しました");
        }
    }

    [RelayCommand]
    private void NavigateToSettings()
    {
        try
        {
            _regionManager.Navigate("MainRegion", typeof(View2));
            _mainWindowViewModel.UpdateNavigationState();
            _logger.LogInformation("設定ビュー(View2)にナビゲートしました");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "設定ビューへのナビゲーションでエラーが発生しました");
        }
    }

    [RelayCommand]
    private void NavigateToAbout()
    {
        try
        {
            _regionManager.Navigate("MainRegion", typeof(View1));
            _mainWindowViewModel.UpdateNavigationState();
            _logger.LogInformation("情報ビュー(View1)にナビゲートしました");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "情報ビューへのナビゲーションでエラーが発生しました");
        }
    }

    public void OnNavigatedTo()
    {
        _logger.LogInformation("MenuViewにナビゲートされました");
    }

    public void OnNavigatedFrom()
    {
        _logger.LogInformation("MenuViewから離脱しました");
    }
}