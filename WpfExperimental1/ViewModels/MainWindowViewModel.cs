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
}