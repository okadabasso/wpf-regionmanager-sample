using System;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.Logging;
using WpfExperimental1.Shared.UI.Navigation;

namespace WpfExperimental1.ViewModels;

public partial class View2ViewModel : ObservableObject, INavigationAware
{
    private readonly ILogger<View2ViewModel> _logger;
    
    [ObservableProperty]
    public partial string Title { get; set; } = "View2 - セカンドビュー";

    public View2ViewModel(ILogger<View2ViewModel> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// ナビゲーション時に呼び出される
    /// </summary>
    public void OnNavigatedTo()
    {
        _logger.LogInformation("View2にナビゲートされました");
    }

    /// <summary>
    /// ナビゲーション離脱時に呼び出される
    /// </summary>
    public void OnNavigatedFrom()
    {
        _logger.LogInformation("View2からナビゲートアウェイされました");
    }
}