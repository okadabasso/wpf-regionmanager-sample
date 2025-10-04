using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace WpfExperimental1.Shared.UI.Navigation;

/// <summary>
/// シンプルなリージョン管理インターフェース
/// </summary>
public interface IRegionManager
{
    /// <summary>
    /// 指定したリージョンに型でナビゲート
    /// </summary>
    /// <param name="regionName">リージョン名</param>
    /// <param name="viewType">ビュー型</param>
    void Navigate(string regionName, Type viewType);

    /// <summary>
    /// リージョンを登録
    /// </summary>
    /// <param name="regionName">リージョン名</param>
    /// <param name="container">コンテナ要素</param>
    void RegisterRegion(string regionName, ContentControl container);
}

/// <summary>
/// シンプルなリージョン管理クラス
/// </summary>
public class RegionManager : IRegionManager
{
    private readonly Dictionary<string, ContentControl> _regions = new();
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<RegionManager> _logger;

    public RegionManager(IServiceProvider serviceProvider, ILogger<RegionManager> logger)
    {
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// リージョンを登録する
    /// </summary>
    /// <param name="regionName">リージョン名</param>
    /// <param name="container">コンテナ要素</param>
    public void RegisterRegion(string regionName, ContentControl container)
    {
        if (string.IsNullOrWhiteSpace(regionName))
            throw new ArgumentException("リージョン名が無効です", nameof(regionName));
        
        if (container == null)
            throw new ArgumentNullException(nameof(container));

        _regions[regionName] = container;
        _logger.LogInformation("リージョン '{RegionName}' が登録されました", regionName);
    }

    /// <summary>
    /// 指定されたリージョンにビューをナビゲートする
    /// </summary>
    /// <param name="regionName">リージョン名</param>
    /// <param name="viewType">ビューの型</param>
    public void Navigate(string regionName, Type viewType)
    {
        if (string.IsNullOrWhiteSpace(regionName))
            throw new ArgumentException("リージョン名が無効です", nameof(regionName));
        
        if (viewType == null)
            throw new ArgumentNullException(nameof(viewType));

        if (!_regions.TryGetValue(regionName, out var region))
        {
            _logger.LogWarning("リージョン '{RegionName}' が見つかりません", regionName);
            return;
        }

        try
        {
            // 現在のビューでOnNavigatedFromを呼び出し
            if (region.Content is FrameworkElement currentView && 
                currentView.DataContext is INavigationAware currentNavigationAware)
            {
                currentNavigationAware.OnNavigatedFrom();
            }

            // 新しいビューを作成
            var view = _serviceProvider.GetRequiredService(viewType) as FrameworkElement;
            if (view == null)
            {
                _logger.LogError("ビュー '{ViewType}' の作成に失敗しました", viewType.Name);
                return;
            }

            // ViewModelでINavigationAwareのOnNavigatedToを呼び出し
            if (view.DataContext is INavigationAware navigationAware)
            {
                navigationAware.OnNavigatedTo();
            }

            region.Content = view;
            _logger.LogInformation("リージョン '{RegionName}' にビュー '{ViewType}' がナビゲートされました", 
                                 regionName, viewType.Name);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ナビゲーション中にエラーが発生しました: Region='{RegionName}', ViewType='{ViewType}'", 
                           regionName, viewType.Name);
            throw;
        }
    }
}

/// <summary>
/// ナビゲーション認識インターフェース
/// </summary>
public interface INavigationAware
{
    /// <summary>
    /// ナビゲーション時に呼び出される
    /// </summary>
    void OnNavigatedTo();

    /// <summary>
    /// ナビゲーション離脱時に呼び出される
    /// </summary>
    void OnNavigatedFrom();
}