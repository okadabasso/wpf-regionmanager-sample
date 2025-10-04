using System;
using System.Collections.Generic;
using System.Linq;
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
/// ナビゲーション履歴エントリ
/// </summary>
public class NavigationHistoryEntry
{
    public Type ViewType { get; set; }
    public DateTime NavigatedAt { get; set; }
    
    public NavigationHistoryEntry(Type viewType)
    {
        ViewType = viewType;
        NavigatedAt = DateTime.Now;
    }
}

/// <summary>
/// リージョン別ナビゲーション履歴管理
/// </summary>
public class NavigationHistory
{
    private readonly List<NavigationHistoryEntry> _history = new();
    private int _currentIndex = -1;

    /// <summary>
    /// 新しいナビゲーションエントリを追加
    /// </summary>
    /// <param name="viewType">ビュー型</param>
    public void Add(Type viewType)
    {
        // 現在位置より後ろの履歴を削除（新しい分岐を作成）
        if (_currentIndex < _history.Count - 1)
        {
            _history.RemoveRange(_currentIndex + 1, _history.Count - _currentIndex - 1);
        }

        _history.Add(new NavigationHistoryEntry(viewType));
        _currentIndex = _history.Count - 1;
    }

    /// <summary>
    /// 前のエントリに戻る
    /// </summary>
    /// <returns>前のエントリがある場合はそのViewType、なければnull</returns>
    public Type? GoBack()
    {
        if (!CanGoBack()) return null;
        
        _currentIndex--;
        return _history[_currentIndex].ViewType;
    }

    /// <summary>
    /// 次のエントリに進む
    /// </summary>
    /// <returns>次のエントリがある場合はそのViewType、なければnull</returns>
    public Type? GoForward()
    {
        if (!CanGoForward()) return null;
        
        _currentIndex++;
        return _history[_currentIndex].ViewType;
    }

    /// <summary>
    /// 戻ることができるかチェック
    /// </summary>
    public bool CanGoBack() => _currentIndex > 0;

    /// <summary>
    /// 進むことができるかチェック
    /// </summary>
    public bool CanGoForward() => _currentIndex < _history.Count - 1;

    /// <summary>
    /// 履歴をクリア
    /// </summary>
    public void Clear()
    {
        _history.Clear();
        _currentIndex = -1;
    }

    /// <summary>
    /// 現在のエントリを取得
    /// </summary>
    public NavigationHistoryEntry? Current => 
        _currentIndex >= 0 && _currentIndex < _history.Count ? _history[_currentIndex] : null;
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
        NavigateInternal(regionName, viewType, addToHistory: true);
    }

    /// <summary>
    /// 内部ナビゲーション処理（履歴追加可否を制御可能）
    /// </summary>
    /// <param name="regionName">リージョン名</param>
    /// <param name="viewType">ビューの型</param>
    /// <param name="addToHistory">履歴に追加するかどうか</param>
    private void NavigateInternal(string regionName, Type viewType, bool addToHistory)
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

            // 履歴に追加（戻る/進む操作の場合は追加しない）
            if (addToHistory && _histories.TryGetValue(regionName, out var history))
            {
                history.Add(viewType);
            }
            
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
            NavigateInternal(regionName, previousViewType, addToHistory: false);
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
            NavigateInternal(regionName, nextViewType, addToHistory: false);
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
    /// ナビゲーション離脱時に呼び出される
    /// </summary>
    void OnNavigatedFrom();
}