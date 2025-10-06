using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace RegionManagerSample.Shared.UI.Navigation;

/// <summary>
/// ナビゲーションイベント引数
/// </summary>
public class NavigationEventArgs : EventArgs
{
    public string RegionName { get; }
    public Type ViewType { get; }
    public DateTime Timestamp { get; }
    public NavigationParameters Parameters { get; }
    
    public NavigationEventArgs(string regionName, Type viewType, NavigationParameters? parameters = null)
    {
        RegionName = regionName;
        ViewType = viewType;
        Timestamp = DateTime.Now;
        Parameters = parameters ?? new NavigationParameters();
    }
}

/// <summary>
/// シンプルなリージョン管理インターフェース
/// </summary>
public interface IRegionManager
{
    /// <summary>
    /// ナビゲーション完了イベント
    /// </summary>
    event EventHandler<NavigationEventArgs>? NavigationCompleted;
    /// <summary>
    /// 指定したリージョンに型でナビゲート
    /// </summary>
    /// <param name="regionName">リージョン名</param>
    /// <param name="viewType">ビュー型</param>
    void Navigate(string regionName, Type viewType);

    /// <summary>
    /// 指定したリージョンに型でナビゲート（パラメータ付き）
    /// </summary>
    /// <param name="regionName">リージョン名</param>
    /// <param name="viewType">ビュー型</param>
    /// <param name="parameters">ナビゲーションパラメータ</param>
    void Navigate(string regionName, Type viewType, NavigationParameters parameters);

    /// <summary>
    /// リージョンを登録
    /// </summary>
    /// <param name="regionName">リージョン名</param>
    /// <param name="container">コンテナ要素</param>
    void RegisterRegion(string regionName, ContentControl container);

    /// <summary>
    /// 指定したリージョンで前のビューに戻る
    /// </summary>
    /// <param name="regionName">リージョン名</param>
    /// <returns>戻ることができた場合はtrue</returns>
    bool GoBack(string regionName);

    /// <summary>
    /// 指定したリージョンで次のビューに進む
    /// </summary>
    /// <param name="regionName">リージョン名</param>
    /// <returns>進むことができた場合はtrue</returns>
    bool GoForward(string regionName);

    /// <summary>
    /// 指定したリージョンで戻ることができるかチェック
    /// </summary>
    /// <param name="regionName">リージョン名</param>
    /// <returns>戻ることができる場合はtrue</returns>
    bool CanGoBack(string regionName);

    /// <summary>
    /// 指定したリージョンで進むことができるかチェック
    /// </summary>
    /// <param name="regionName">リージョン名</param>
    /// <returns>進むことができる場合はtrue</returns>
    bool CanGoForward(string regionName);

    /// <summary>
    /// 指定したリージョンの履歴をクリア
    /// </summary>
    /// <param name="regionName">リージョン名</param>
    void ClearHistory(string regionName);
}

/// <summary>
/// シンプルなリージョン管理クラス
/// </summary>
public class RegionManager : IRegionManager
{
    private readonly Dictionary<string, ContentControl> _regions = new();
    private readonly Dictionary<string, NavigationHistory> _histories = new();
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<RegionManager> _logger;

    /// <summary>
    /// ナビゲーション完了イベント
    /// </summary>
    public event EventHandler<NavigationEventArgs>? NavigationCompleted;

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
        
        // 履歴も初期化
        if (!_histories.ContainsKey(regionName))
        {
            _histories[regionName] = new NavigationHistory();
        }
        
        _logger.LogInformation("リージョン '{RegionName}' が登録されました", regionName);
    }

    /// <summary>
    /// 指定されたリージョンにビューをナビゲートする
    /// </summary>
    /// <param name="regionName">リージョン名</param>
    /// <param name="viewType">ビューの型</param>
    public void Navigate(string regionName, Type viewType)
    {
        NavigateInternal(regionName, viewType, null, true);
    }

    /// <summary>
    /// 指定されたリージョンにビューをナビゲートする（パラメータ付き）
    /// </summary>
    /// <param name="regionName">リージョン名</param>
    /// <param name="viewType">ビューの型</param>
    /// <param name="parameters">ナビゲーションパラメータ</param>
    public void Navigate(string regionName, Type viewType, NavigationParameters parameters)
    {
        NavigateInternal(regionName, viewType, parameters, true);
    }

    /// <summary>
    /// 内部ナビゲーション処理（履歴追加可否を制御可能）
    /// </summary>
    /// <param name="regionName">リージョン名</param>
    /// <param name="viewType">ビューの型</param>
    /// <param name="parameters">ナビゲーションパラメータ</param>
    /// <param name="addToHistory">履歴に追加するかどうか</param>
    private void NavigateInternal(string regionName, Type viewType, NavigationParameters? parameters, bool addToHistory)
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
            // パラメータがnullの場合は空のパラメータを作成
            parameters ??= new NavigationParameters();
            
            // 現在のビューでOnNavigatedFromを呼び出し
            if (region.Content is FrameworkElement currentView && 
                currentView.DataContext is INavigationAware currentNavigationAware)
            {
                currentNavigationAware.OnNavigatedFrom(parameters);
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
                navigationAware.OnNavigatedTo(parameters);
            }

            region.Content = view;

            // 履歴に追加（戻る/進む操作の場合は追加しない）
            if (addToHistory && _histories.TryGetValue(regionName, out var history))
            {
                history.Add(viewType);
            }
            
            _logger.LogInformation("リージョン '{RegionName}' にビュー '{ViewType}' がナビゲートされました", 
                                 regionName, viewType.Name);
            
            // ナビゲーション完了イベントを発火（パラメータ付き）
            NavigationCompleted?.Invoke(this, new NavigationEventArgs(regionName, viewType, parameters));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ナビゲーション中にエラーが発生しました: Region='{RegionName}', ViewType='{ViewType}'", 
                           regionName, viewType.Name);
            throw;
        }
    }

    /// <summary>
    /// 指定したリージョンで前のビューに戻る
    /// </summary>
    /// <param name="regionName">リージョン名</param>
    /// <returns>戻ることができた場合はtrue</returns>
    public bool GoBack(string regionName)
    {
        if (string.IsNullOrWhiteSpace(regionName))
            return false;

        if (!_histories.TryGetValue(regionName, out var history))
            return false;

        var previousViewType = history.GoBack();
        if (previousViewType == null)
            return false;

        try
        {
            NavigateInternal(regionName, previousViewType, null, false);
            _logger.LogInformation("リージョン '{RegionName}' で前のビューに戻りました: {ViewType}", 
                                 regionName, previousViewType.Name);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "戻る操作中にエラーが発生しました: Region='{RegionName}'", regionName);
            return false;
        }
    }

    /// <summary>
    /// 指定したリージョンで次のビューに進む
    /// </summary>
    /// <param name="regionName">リージョン名</param>
    /// <returns>進むことができた場合はtrue</returns>
    public bool GoForward(string regionName)
    {
        if (string.IsNullOrWhiteSpace(regionName))
            return false;

        if (!_histories.TryGetValue(regionName, out var history))
            return false;

        var nextViewType = history.GoForward();
        if (nextViewType == null)
            return false;

        try
        {
            NavigateInternal(regionName, nextViewType, null, false);
            _logger.LogInformation("リージョン '{RegionName}' で次のビューに進みました: {ViewType}", 
                                 regionName, nextViewType.Name);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "進む操作中にエラーが発生しました: Region='{RegionName}'", regionName);
            return false;
        }
    }

    /// <summary>
    /// 指定したリージョンで戻ることができるかチェック
    /// </summary>
    /// <param name="regionName">リージョン名</param>
    /// <returns>戻ることができる場合はtrue</returns>
    public bool CanGoBack(string regionName)
    {
        if (string.IsNullOrWhiteSpace(regionName))
            return false;

        return _histories.TryGetValue(regionName, out var history) && history.CanGoBack();
    }

    /// <summary>
    /// 指定したリージョンで進むことができるかチェック
    /// </summary>
    /// <param name="regionName">リージョン名</param>
    /// <returns>進むことができる場合はtrue</returns>
    public bool CanGoForward(string regionName)
    {
        if (string.IsNullOrWhiteSpace(regionName))
            return false;

        return _histories.TryGetValue(regionName, out var history) && history.CanGoForward();
    }

    /// <summary>
    /// 指定したリージョンの履歴をクリア
    /// </summary>
    /// <param name="regionName">リージョン名</param>
    public void ClearHistory(string regionName)
    {
        if (string.IsNullOrWhiteSpace(regionName))
            return;

        if (_histories.TryGetValue(regionName, out var history))
        {
            history.Clear();
            _logger.LogInformation("リージョン '{RegionName}' の履歴をクリアしました", regionName);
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
    /// ナビゲーション時に呼び出される（パラメータ付き）
    /// </summary>
    /// <param name="parameters">ナビゲーションパラメータ</param>
    void OnNavigatedTo(NavigationParameters parameters)
    {
        // デフォルト実装：パラメータなしのメソッドを呼び出し
        OnNavigatedTo();
    }

    /// <summary>
    /// ナビゲーション離脱時に呼び出される
    /// </summary>
    void OnNavigatedFrom();

    /// <summary>
    /// ナビゲーション離脱時に呼び出される（パラメータ付き）
    /// </summary>
    /// <param name="parameters">ナビゲーションパラメータ</param>
    void OnNavigatedFrom(NavigationParameters parameters)
    {
        // デフォルト実装：パラメータなしのメソッドを呼び出し
        OnNavigatedFrom();
    }
}