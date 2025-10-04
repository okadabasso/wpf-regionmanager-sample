using System;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.Logging;
using WpfExperimental1.Shared.UI.Navigation;

namespace WpfExperimental1.ViewModels;

public partial class View1ViewModel : ObservableObject, INavigationAware
{
    private readonly ILogger<View1ViewModel> _logger;
    
    [ObservableProperty]
    public partial string Title { get; set; } = "View1 - メインビュー";

    public View1ViewModel(ILogger<View1ViewModel> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// ナビゲーション時に呼び出される
    /// </summary>
    public void OnNavigatedTo()
    {
        _logger.LogInformation("View1にナビゲートされました");
    }

    /// <summary>
    /// ナビゲーション離脱時に呼び出される
    /// </summary>
    public void OnNavigatedFrom()
    {
        _logger.LogInformation("View1からナビゲートアウェイされました");
    }
}
