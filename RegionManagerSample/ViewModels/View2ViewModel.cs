using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using RegionManagerSample.Shared.UI.Navigation;

namespace RegionManagerSample.ViewModels;

public partial class View2ViewModel : ObservableObject, INavigationAware
{
    private readonly ILogger<View2ViewModel> _logger;

    [ObservableProperty]
    public partial string Title { get; set; } = "View2 - セカンドビュー";

    [ObservableProperty]
    public partial string ParameterInfo { get; set; } = "パラメータなし";

    [ObservableProperty]
    public partial int UserId { get; set; }

    [ObservableProperty]
    public partial string UserName { get; set; } = "";

    [ObservableProperty]
    public partial string Theme { get; set; } = "";

    [ObservableProperty]
    public partial DateTime? LastLogin { get; set; }

    [ObservableProperty]
    public partial bool IsAdmin { get; set; }

    IRegionManager _regionManager;

    public View2ViewModel(ILogger<View2ViewModel> logger, IRegionManager regionManager)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _regionManager = regionManager ?? throw new ArgumentNullException(nameof(regionManager));
    }

    /// <summary>
    /// ナビゲーション時に呼び出される
    /// </summary>
    public void OnNavigatedTo()
    {
        _logger.LogInformation("View2にナビゲートされました");
    }

    /// <summary>
    /// ナビゲーション時に呼び出される（パラメータ付き）
    /// </summary>
    /// <param name="parameters">ナビゲーションパラメータ</param>
    public void OnNavigatedTo(NavigationParameters parameters)
    {
        _logger.LogInformation("View2にパラメータ付きでナビゲートされました: {Parameters}", parameters.ToString());
        
        // パラメータを取得してプロパティに設定
        UserId = parameters.GetValueOrDefault<int>("UserId", 0);
        UserName = parameters.GetValueOrDefault<string>("UserName", "未設定");
        Theme = parameters.GetValueOrDefault<string>("Theme", "Light");
        LastLogin = parameters.GetValueOrDefault<DateTime?>("LastLogin");
        IsAdmin = parameters.GetValueOrDefault<bool>("IsAdmin", false);
        
        // パラメータ情報を文字列で表示
        ParameterInfo = $"受信パラメータ: UserId={UserId}, UserName={UserName}, Theme={Theme}, " +
                       $"LastLogin={LastLogin?.ToString("yyyy/MM/dd HH:mm") ?? "なし"}, IsAdmin={IsAdmin}";
        
        Title = parameters.Count > 0 ? 
            $"View2 - パラメータ付きビュー ({parameters.Count}個)" : 
            "View2 - セカンドビュー";
    }

    /// <summary>
    /// ナビゲーション離脱時に呼び出される
    /// </summary>
    public void OnNavigatedFrom()
    {
        _logger.LogInformation("View2からナビゲートアウェイされました");
    }
    [RelayCommand]
    private void GoBack()
    {
        _logger.LogInformation("戻るボタンがクリックされました");
        _regionManager.GoBack("MainRegion");
    }
}