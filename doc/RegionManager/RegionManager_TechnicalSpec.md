# RegionManager 技術仕様書

## 1. アーキテクチャ詳細

### 1.1 クラス図

```
IRegionManager (Interface)
├── Navigate(string, Type)
└── RegisterRegion(string, ContentControl)

RegionManager (Class)
├── _regions: Dictionary<string, ContentControl>
├── _serviceProvider: IServiceProvider
├── _logger: ILogger<RegionManager>
├── Navigate(string, Type)
└── RegisterRegion(string, ContentControl)

INavigationAware (Interface)
├── OnNavigatedTo()
└── OnNavigatedFrom()

RegionManagerAttachedProperties (Static Class)
├── RegionNameProperty
├── RegionManagerProperty
├── GetRegionName(DependencyObject)
├── SetRegionName(DependencyObject, string)
├── GetRegionManager(DependencyObject)
└── SetRegionManager(DependencyObject, IRegionManager)
```

### 1.2 データフロー

```
1. ユーザーアクション (ボタンクリック)
   ↓
2. MainWindowViewModel.NavigateToViewXCommand
   ↓
3. _regionManager.Navigate("MainRegion", typeof(ViewX))
   ↓
4. RegionManager.Navigate()
   ├── 現在のView.DataContext.OnNavigatedFrom()
   ├── DI コンテナから新しいViewを作成
   ├── 新しいView.DataContext.OnNavigatedTo()
   └── ContentControl.Content = 新しいView
   ↓
5. UI更新完了
```

## 2. 実装詳細

### 2.1 RegionManager.cs

```csharp
/// <summary>
/// リージョンベースナビゲーションの核となるクラス
/// DIコンテナとログ機能を使用してビューの管理を行う
/// </summary>
public class RegionManager : IRegionManager
{
    // リージョン名とContentControlのマッピング
    private readonly Dictionary<string, ContentControl> _regions = new();
    
    // DIコンテナからビューインスタンスを取得
    private readonly IServiceProvider _serviceProvider;
    
    // ナビゲーション操作をログ出力
    private readonly ILogger<RegionManager> _logger;

    /// <summary>
    /// 指定されたリージョンにビューをナビゲートする
    /// </summary>
    /// <param name="regionName">対象リージョン名</param>
    /// <param name="viewType">表示するビューの型</param>
    public void Navigate(string regionName, Type viewType)
    {
        // 1. 入力値検証
        if (string.IsNullOrWhiteSpace(regionName))
            throw new ArgumentException("リージョン名が無効です", nameof(regionName));
        
        if (viewType == null)
            throw new ArgumentNullException(nameof(viewType));

        // 2. リージョン存在確認
        if (!_regions.TryGetValue(regionName, out var region))
        {
            _logger.LogWarning("リージョン '{RegionName}' が見つかりません", regionName);
            return;
        }

        try
        {
            // 3. 現在のビューのクリーンアップ
            if (region.Content is FrameworkElement currentView && 
                currentView.DataContext is INavigationAware currentNavigationAware)
            {
                currentNavigationAware.OnNavigatedFrom();
            }

            // 4. 新しいビューの作成（DIコンテナから）
            var view = _serviceProvider.GetRequiredService(viewType) as FrameworkElement;
            if (view == null)
            {
                _logger.LogError("ビュー '{ViewType}' の作成に失敗しました", viewType.Name);
                return;
            }

            // 5. 新しいビューの初期化
            if (view.DataContext is INavigationAware navigationAware)
            {
                navigationAware.OnNavigatedTo();
            }

            // 6. UI更新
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
```

### 2.2 RegionManagerExtensions.cs

```csharp
/// <summary>
/// XAML統合のための添付プロパティ
/// 宣言的にリージョンを設定できる
/// </summary>
public static class RegionManagerAttachedProperties
{
    /// <summary>
    /// リージョン名設定用添付プロパティ
    /// 使用例: navigation:RegionManagerAttachedProperties.RegionName="MainRegion"
    /// </summary>
    public static readonly DependencyProperty RegionNameProperty =
        DependencyProperty.RegisterAttached(
            "RegionName",
            typeof(string),
            typeof(RegionManagerAttachedProperties),
            new PropertyMetadata(null, OnRegionNameChanged));

    /// <summary>
    /// RegionName変更時の自動登録処理
    /// ContentControlにRegionNameが設定されると自動的にRegionManagerに登録される
    /// </summary>
    private static void OnRegionNameChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is ContentControl contentControl && e.NewValue is string regionName)
        {
            var regionManager = GetRegionManager(contentControl);
            if (regionManager != null)
            {
                // 即座に登録
                regionManager.RegisterRegion(regionName, contentControl);
            }
            else
            {
                // RegionManagerが後で設定される場合に対応
                contentControl.Loaded += (sender, args) =>
                {
                    var manager = GetRegionManager(contentControl);
                    manager?.RegisterRegion(regionName, contentControl);
                };
            }
        }
    }
}
```

## 3. 設計判断と理由

### 3.1 シンプルな設計方針

| 項目 | 設計判断 | 理由 |
|------|----------|------|
| パラメーター受け渡し | 非対応 | 複雑性を避け、ViewModelでのデータ取得を推奨 |
| 履歴機能 | 非対応 | ナビゲーションロジックをシンプルに保つ |
| 複数ビュー表示 | 非対応 | 1リージョン1ビューの明確な関係性を維持 |
| アニメーション | 非対応 | UIフレームワークの標準機能を使用 |

### 3.2 依存関係の最小化

```csharp
// 必要最小限の依存関係のみ
public RegionManager(IServiceProvider serviceProvider, ILogger<RegionManager> logger)
{
    _serviceProvider = serviceProvider;  // DIコンテナアクセス用
    _logger = logger;                   // ログ出力用のみ
}
```

### 3.3 例外処理戦略

```csharp
// エラー時は例外を上位に伝播
// ログ出力後に再スロー
catch (Exception ex)
{
    _logger.LogError(ex, "詳細なエラー情報");
    throw;  // 呼び出し元で適切に処理させる
}
```

## 4. パフォーマンス考慮事項

### 4.1 メモリ管理

- **ビューインスタンス**: DIコンテナでTransientとして登録し、毎回新しいインスタンスを作成
- **リージョン登録**: Dictionaryで高速アクセス（O(1)）
- **WeakReference不使用**: シンプルさを優先し、GCに依存

### 4.2 UI応答性

```csharp
// UI更新は同期処理で高速
region.Content = view;  // WPFの標準的なコンテンツ更新

// 非同期処理が必要な場合はViewModel側で実装
public async void OnNavigatedTo()
{
    await LoadDataAsync();  // ViewModelで非同期データ読み込み
}
```

## 5. 拡張性

### 5.1 将来の拡張ポイント

```csharp
// 1. パラメーター受け渡し拡張例
public interface IRegionManagerExtended : IRegionManager
{
    void Navigate(string regionName, Type viewType, object parameters);
}

// 2. アニメーション拡張例
public interface IRegionManagerAnimated : IRegionManager
{
    void NavigateWithAnimation(string regionName, Type viewType, TimeSpan duration);
}

// 3. 履歴機能拡張例
public interface IRegionManagerWithHistory : IRegionManager
{
    bool CanGoBack(string regionName);
    void GoBack(string regionName);
}
```

### 5.2 カスタムビューファクトリ

```csharp
// DIコンテナ以外のビュー作成方法
public interface IViewFactory
{
    object CreateView(Type viewType);
}

// RegionManagerに追加する場合
public RegionManager(IServiceProvider serviceProvider, IViewFactory viewFactory, ILogger logger)
{
    // カスタムファクトリを使用したビュー作成
}
```

## 6. テスト戦略

### 6.1 ユニットテスト例

```csharp
[Test]
public void Navigate_ValidParameters_ShouldUpdateRegionContent()
{
    // Arrange
    var mockServiceProvider = new Mock<IServiceProvider>();
    var mockLogger = new Mock<ILogger<RegionManager>>();
    var contentControl = new ContentControl();
    var regionManager = new RegionManager(mockServiceProvider.Object, mockLogger.Object);
    
    regionManager.RegisterRegion("TestRegion", contentControl);
    mockServiceProvider.Setup(sp => sp.GetRequiredService(typeof(TestView)))
                      .Returns(new TestView());

    // Act
    regionManager.Navigate("TestRegion", typeof(TestView));

    // Assert
    Assert.IsInstanceOf<TestView>(contentControl.Content);
}
```

### 6.2 統合テスト例

```csharp
[Test]
public void FullNavigationFlow_ShouldCallNavigationAwareMethods()
{
    // DIコンテナとRegionManagerを含む完全なフロー テスト
    var container = new Container();
    container.Register<IRegionManager, RegionManager>();
    container.Register<TestView>();
    container.Register<TestViewModel>();
    
    // ナビゲーション実行とINavigationAwareメソッド呼び出し確認
}
```

## 7. デバッグとログ

### 7.1 ログレベル

```csharp
LogLevel.Information: 正常なナビゲーション操作
LogLevel.Warning:     リージョンが見つからない場合
LogLevel.Error:       ビュー作成失敗、例外発生
LogLevel.Debug:       内部状態の詳細（本実装では未使用）
```

### 7.2 デバッグ時の確認ポイント

1. **DIコンテナ登録**: すべてのViewとViewModelが登録されているか
2. **RegionName設定**: XAMLで正しいリージョン名が設定されているか
3. **DataContext**: ViewのDataContextが正しく設定されているか
4. **INavigationAware実装**: ViewModelで正しく実装されているか

## 8. コーディング規約

### 8.1 命名規約

```csharp
// リージョン名: PascalCase + "Region"サフィックス
"MainRegion", "SidebarRegion", "ContentRegion"

// ビュー名: PascalCase
typeof(View1), typeof(UserListView), typeof(SettingsView)

// ViewModel名: ビュー名 + "ViewModel"サフィックス
View1ViewModel, UserListViewModel, SettingsViewModel
```

### 8.2 エラーメッセージ規約

```csharp
// 日本語メッセージ（ユーザー向け）
"リージョン '{RegionName}' が見つかりません"

// 英語メッセージ（開発者向け例外）
throw new ArgumentException("Invalid region name", nameof(regionName));
```

この技術仕様書により、RegionManagerの内部動作と設計思想を詳細に理解できます。