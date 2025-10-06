using System;
using System.Collections.Generic;

namespace RegionManagerSample.Shared.UI.Navigation;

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