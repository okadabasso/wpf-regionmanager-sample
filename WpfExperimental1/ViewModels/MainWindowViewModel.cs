using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using WpfExperimental1.Views;
using WpfExperimental1.Shared.UI.Navigation;

namespace WpfExperimental1.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    private readonly ILogger<MainWindowViewModel> _logger;
    private readonly IRegionManager _regionManager;
    
    [ObservableProperty]
    public partial string Title { get; set; } = "RegionManager Demo";

    /// <summary>
    /// RegionManagerプロパティ（XAMLバインディング用）
    /// </summary>
    public IRegionManager RegionManager => _regionManager;

    public MainWindowViewModel(ILogger<MainWindowViewModel> logger, IRegionManager regionManager)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _regionManager = regionManager ?? throw new ArgumentNullException(nameof(regionManager));
        
        // ナビゲーション完了イベントを購読
        _regionManager.NavigationCompleted += OnNavigationCompleted;
    }

    /// <summary>
    /// ナビゲーション完了時のイベントハンドラー
    /// </summary>
    private void OnNavigationCompleted(object? sender, NavigationEventArgs e)
    {
        // MainRegionのナビゲーションのみ反応
        if (e.RegionName == "MainRegion")
        {
            UpdateNavigationState();
            _logger.LogInformation("ナビゲーション状態を更新しました: {ViewType}", e.ViewType.Name);
        }
    }

    [RelayCommand]
    private void NavigateToView1()
    {
        try
        {
            _regionManager.Navigate("MainRegion", typeof(View1));
            _logger.LogInformation("View1にナビゲートしました");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "View1への移動中にエラーが発生しました");
        }
    }

    [RelayCommand]
    private void NavigateToView2()
    {
        try
        {
            _regionManager.Navigate("MainRegion", typeof(View2));
            _logger.LogInformation("View2にナビゲートしました");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "View2への移動中にエラーが発生しました");
        }
    }

    [RelayCommand]
    private void GoBack()
    {
        try
        {
            if (_regionManager.GoBack("MainRegion"))
            {
                _logger.LogInformation("前のビューに戻りました");
            }
            else
            {
                _logger.LogInformation("戻る履歴がありません");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "戻る操作中にエラーが発生しました");
        }
    }

    [RelayCommand]
    private void GoForward()
    {
        try
        {
            if (_regionManager.GoForward("MainRegion"))
            {
                _logger.LogInformation("次のビューに進みました");
            }
            else
            {
                _logger.LogInformation("進む履歴がありません");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "進む操作中にエラーが発生しました");
        }
    }

    /// <summary>
    /// 戻ることができるかどうか
    /// </summary>
    public bool CanGoBack => _regionManager.CanGoBack("MainRegion");

    /// <summary>
    /// 進むことができるかどうか
    /// </summary>
    public bool CanGoForward => _regionManager.CanGoForward("MainRegion");

    /// <summary>
    /// 履歴状態の更新通知（ナビゲーション後に呼び出す）
    /// </summary>
    public void UpdateNavigationState()
    {
        OnPropertyChanged(nameof(CanGoBack));
        OnPropertyChanged(nameof(CanGoForward));
    }
}