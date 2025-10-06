using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using RegionManagerSample.Shared.UI.Navigation;
using RegionManagerSample.Views;

namespace RegionManagerSample.ViewModels;

/// <summary>
/// メニューのViewModel
/// </summary>
public partial class MenuViewModel : ObservableObject, INavigationAware
{
    private readonly IRegionManager _regionManager;
    private readonly ILogger<MenuViewModel> _logger;

    public MenuViewModel(IRegionManager regionManager, ILogger<MenuViewModel> logger)
    {
        _regionManager = regionManager ?? throw new ArgumentNullException(nameof(regionManager));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    [RelayCommand]
    private void NavigateToHome()
    {
        try
        {
            _regionManager.Navigate("MainRegion", typeof(View1));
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
            // パラメータ付きナビゲーションのサンプル
            var parameters = new NavigationParameters(new
            {
                UserId = 12345,
                UserName = "田中太郎",
                Theme = "Dark",
                LastLogin = DateTime.Now.AddDays(-1),
                IsAdmin = true
            });

            _regionManager.Navigate("MainRegion", typeof(View2), parameters);
            _logger.LogInformation("設定ビュー(View2)にパラメータ付きでナビゲートしました: {Parameters}", parameters.ToString());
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