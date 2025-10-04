# RegionManager - シンプルなWPFナビゲーションシステム

## 概要

RegionManagerは、WPFアプリケーション用のシンプルなリージョンベースナビゲーションシステムです。Prismライブラリにインスパイアされていますが、必要最小限の機能のみを提供します。

## 主な機能

- **リージョンベースナビゲーション**: 指定されたリージョンにビューを表示
- **型安全なナビゲーション**: Type指定によるビューナビゲーション
- **ライフサイクル通知**: INavigationAwareインターフェースによる画面遷移の通知
- **XAML統合**: 添付プロパティによる宣言的なリージョン設定
- **依存性注入対応**: DIコンテナとの統合

## アーキテクチャ

### コアコンポーネント

1. **IRegionManager**: ナビゲーション機能を定義するインターフェース
2. **RegionManager**: 実際のナビゲーション処理を行う実装クラス
3. **INavigationAware**: ビューモデルでナビゲーション通知を受け取るためのインターフェース
4. **RegionManagerAttachedProperties**: XAML統合のための添付プロパティ

## 使用方法

### 1. 基本セットアップ

#### DIコンテナでの登録

```csharp
// App.xaml.cs
private IContainer BuildContainer(IServiceCollection services)
{
    var container = new Container()
        .WithDependencyInjectionAdapter(services);

    // RegionManagerの登録
    container.Register<IRegionManager, RegionManager>(Reuse.Singleton);

    // ViewModelsとViewsの登録
    container.Register<MainWindowViewModel>(Reuse.Singleton);
    container.Register<View1>(Reuse.Transient);
    container.Register<View2>(Reuse.Transient);
    container.Register<View1ViewModel>(Reuse.Transient);
    container.Register<View2ViewModel>(Reuse.Transient);

    return container;
}
```

### 2. XAML設定

#### MainWindow.xaml

```xml
<Window x:Class="WpfExperimental1.Views.MainWindow"
        xmlns:navigation="clr-namespace:WpfExperimental1.Shared.UI.Navigation">
    
    <DockPanel navigation:RegionManagerAttachedProperties.RegionManager="{Binding RegionManager}">
        
        <!-- ナビゲーションボタン -->
        <StackPanel DockPanel.Dock="Top" Orientation="Horizontal">
            <Button Content="View1" Command="{Binding NavigateToView1Command}"/>
            <Button Content="View2" Command="{Binding NavigateToView2Command}"/>
        </StackPanel>
        
        <!-- メインコンテンツ領域 -->
        <ContentControl navigation:RegionManagerAttachedProperties.RegionName="MainRegion"/>
        
    </DockPanel>
</Window>
```

### 3. ViewModel実装

#### MainWindowViewModel.cs

```csharp
public partial class MainWindowViewModel : ObservableObject
{
    private readonly IRegionManager _regionManager;

    public IRegionManager RegionManager => _regionManager;

    public MainWindowViewModel(IRegionManager regionManager)
    {
        _regionManager = regionManager;
    }

    [RelayCommand]
    private void NavigateToView1()
    {
        _regionManager.Navigate("MainRegion", typeof(View1));
    }

    [RelayCommand]
    private void NavigateToView2()
    {
        _regionManager.Navigate("MainRegion", typeof(View2));
    }
}
```

#### 個別ViewModel（INavigationAware対応）

```csharp
public partial class View1ViewModel : ObservableObject, INavigationAware
{
    private readonly ILogger<View1ViewModel> _logger;
    
    [ObservableProperty]
    public partial string Title { get; set; } = "View1 - メインビュー";

    public View1ViewModel(ILogger<View1ViewModel> logger)
    {
        _logger = logger;
    }

    public void OnNavigatedTo()
    {
        _logger.LogInformation("View1にナビゲートされました");
        // ビューが表示される際の処理
    }

    public void OnNavigatedFrom()
    {
        _logger.LogInformation("View1からナビゲートアウェイされました");
        // ビューから離れる際の処理
    }
}
```

### 4. View実装

#### View1.xaml

```xml
<UserControl x:Class="WpfExperimental1.Views.View1">
    <Grid Background="LightBlue">
        <TextBlock Text="{Binding Title}" 
                   FontSize="32" 
                   HorizontalAlignment="Center" 
                   VerticalAlignment="Center"/>
    </Grid>
</UserControl>
```

#### View1.xaml.cs

```csharp
public partial class View1 : UserControl
{
    public View1(View1ViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
```

## API リファレンス

### IRegionManager

```csharp
public interface IRegionManager
{
    // 指定したリージョンに型でナビゲート
    void Navigate(string regionName, Type viewType);
    
    // リージョンを登録
    void RegisterRegion(string regionName, ContentControl container);
}
```

### INavigationAware

```csharp
public interface INavigationAware
{
    // ナビゲーション時に呼び出される
    void OnNavigatedTo();
    
    // ナビゲーション離脱時に呼び出される  
    void OnNavigatedFrom();
}
```

### RegionManagerAttachedProperties

```csharp
// リージョン名を設定
navigation:RegionManagerAttachedProperties.RegionName="MainRegion"

// RegionManagerインスタンスを設定
navigation:RegionManagerAttachedProperties.RegionManager="{Binding RegionManager}"
```

## 技術仕様

### 要件

- .NET 9.0
- WPF
- CommunityToolkit.Mvvm 8.4.0
- DryIoc 6.2.0（DIコンテナ）
- Microsoft.Extensions.Logging（ログ出力）

### フォルダ構成

```
WpfExperimental1/
├── Shared/
│   └── UI/
│       └── Navigation/
│           ├── RegionManager.cs          # コア実装
│           └── RegionManagerExtensions.cs # XAML統合
├── Views/
│   ├── MainWindow.xaml                   # メインウィンドウ
│   ├── View1.xaml                        # ビュー1
│   └── View2.xaml                        # ビュー2
├── ViewModels/
│   ├── MainWindowViewModel.cs            # メインViewModel
│   ├── View1ViewModel.cs                 # ビュー1ViewModel  
│   └── View2ViewModel.cs                 # ビュー2ViewModel
└── App.xaml.cs                          # アプリケーション設定
```

## 使用例とベストプラクティス

### 1. ナビゲーションパターン

```csharp
// 基本的なナビゲーション
_regionManager.Navigate("MainRegion", typeof(View1));

// 条件付きナビゲーション
if (canNavigate)
{
    _regionManager.Navigate("MainRegion", typeof(View2));
}
```

### 2. INavigationAwareの活用

```csharp
public void OnNavigatedTo()
{
    // データの読み込み
    LoadData();
    
    // UIの初期化
    InitializeUI();
    
    // タイマー開始など
    StartTimer();
}

public void OnNavigatedFrom()
{
    // リソースのクリーンアップ
    CleanupResources();
    
    // タイマー停止など
    StopTimer();
}
```

### 3. エラーハンドリング

```csharp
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
        // エラー処理
    }
}
```

## 制限事項

- **パラメーター受け渡し**: 現在のバージョンではナビゲーション時のパラメーター受け渡しは非対応
- **履歴機能**: 戻る/進む機能は非対応
- **複数ビュー**: 1つのリージョンに同時に複数のビューを表示することは非対応
- **アニメーション**: ビュー切り替え時のアニメーション機能は非対応

## トラブルシューティング

### よくある問題

1. **ビューが表示されない**
   - DIコンテナにビューとViewModelが登録されているか確認
   - RegionNameが正しく設定されているか確認

2. **OnNavigatedToが呼ばれない**
   - ViewModelがINavigationAwareを実装しているか確認
   - ViewのDataContextが正しく設定されているか確認

3. **ビルドエラー**
   - 必要なNuGetパッケージがインストールされているか確認
   - 名前空間のusingが正しいか確認

## ライセンス

このプロジェクトはサンプル用途で作成されています。Prismライブラリとは独立した実装です。

## 参考資料

- [Prism Library Documentation](https://prismlibrary.com/)
- [CommunityToolkit.Mvvm Documentation](https://docs.microsoft.com/en-us/dotnet/communitytoolkit/mvvm/)
- [DryIoc Documentation](https://github.com/dadhi/DryIoc)