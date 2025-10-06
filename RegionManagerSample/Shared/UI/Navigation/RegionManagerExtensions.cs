using System;
using System.Windows;
using System.Windows.Controls;

namespace RegionManagerSample.Shared.UI.Navigation;

/// <summary>
/// RegionManager用の添付プロパティ
/// </summary>
public static class RegionManagerAttachedProperties
{
    #region RegionName 添付プロパティ

    /// <summary>
    /// RegionName添付プロパティ
    /// </summary>
    public static readonly DependencyProperty RegionNameProperty =
        DependencyProperty.RegisterAttached(
            "RegionName",
            typeof(string),
            typeof(RegionManagerAttachedProperties),
            new PropertyMetadata(null, OnRegionNameChanged));

    /// <summary>
    /// RegionNameを取得
    /// </summary>
    /// <param name="obj">対象要素</param>
    /// <returns>リージョン名</returns>
    public static string GetRegionName(DependencyObject obj)
    {
        return (string)obj.GetValue(RegionNameProperty);
    }

    /// <summary>
    /// RegionNameを設定
    /// </summary>
    /// <param name="obj">対象要素</param>
    /// <param name="value">リージョン名</param>
    public static void SetRegionName(DependencyObject obj, string value)
    {
        obj.SetValue(RegionNameProperty, value);
    }

    /// <summary>
    /// RegionName変更時の処理
    /// </summary>
    /// <param name="d">対象要素</param>
    /// <param name="e">イベント引数</param>
    private static void OnRegionNameChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is ContentControl contentControl && e.NewValue is string regionName)
        {
            // RegionManagerに自動登録
            var regionManager = GetRegionManager(contentControl);
            if (regionManager != null)
            {
                regionManager.RegisterRegion(regionName, contentControl);
            }
            else
            {
                // アプリケーション起動後に登録するため、Loadedイベントを待つ
                contentControl.Loaded += (sender, args) =>
                {
                    var manager = GetRegionManager(contentControl);
                    if (manager != null)
                    {
                        manager.RegisterRegion(regionName, contentControl);
                    }
                };
            }
        }
    }

    #endregion

    #region RegionManager 添付プロパティ

    /// <summary>
    /// RegionManager添付プロパティ
    /// </summary>
    public static readonly DependencyProperty RegionManagerProperty =
        DependencyProperty.RegisterAttached(
            "RegionManager",
            typeof(IRegionManager),
            typeof(RegionManagerAttachedProperties),
            new PropertyMetadata(null));

    /// <summary>
    /// RegionManagerを取得
    /// </summary>
    /// <param name="obj">対象要素</param>
    /// <returns>RegionManager</returns>
    public static IRegionManager? GetRegionManager(DependencyObject obj)
    {
        var regionManager = (IRegionManager?)obj.GetValue(RegionManagerProperty);
        if (regionManager == null)
        {
            // 親要素からRegionManagerを検索
            var parent = LogicalTreeHelper.GetParent(obj);
            if (parent != null)
            {
                regionManager = GetRegionManager(parent);
            }
        }
        return regionManager;
    }

    /// <summary>
    /// RegionManagerを設定
    /// </summary>
    /// <param name="obj">対象要素</param>
    /// <param name="value">RegionManager</param>
    public static void SetRegionManager(DependencyObject obj, IRegionManager value)
    {
        obj.SetValue(RegionManagerProperty, value);
    }

    #endregion
}