# RegionManager クイックスタートガイド

## 🚀 5分で始める RegionManager

このガイドでは、RegionManagerを使った基本的なWPFナビゲーションアプリケーションを最短で作成する方法を説明します。

## 📋 前提条件

- Visual Studio 2022 以降
- .NET 9.0 SDK
- WPF プロジェクトテンプレート

## 🛠️ ステップ1: プロジェクト作成

```bash
# 新しいWPFプロジェクトを作成
dotnet new wpf -n MyRegionApp
cd MyRegionApp
```

## 📦 ステップ2: NuGetパッケージ追加

```xml
<!-- MyRegionApp.csproj に追加 -->
<PackageReference Include="CommunityToolkit.Mvvm" Version="8.4.0" />
<PackageReference Include="DryIoc.dll" Version="6.2.0" />
<PackageReference Include="DryIoc.Microsoft.DependencyInjection" Version="8.0.0" />
<PackageReference Include="Microsoft.Extensions.Logging" Version="9.0.0" />
<PackageReference Include="NLog.Extensions.Logging" Version="5.3.15" />
```

## 📁 ステップ3: フォルダ構造作成

```
MyRegionApp/
├── Shared/
│   └── UI/
│       └── Navigation/
├── Views/
└── ViewModels/
```

## 📝 ステップ4: RegionManagerコア実装

### IRegionManager.cs + RegionManager.cs

```csharp
// Shared/UI/Navigation/RegionManager.cs
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace MyRegionApp.Shared.UI.Navigation;

public interface IRegionManager
{
    void Navigate(string regionName, Type viewType);
    void RegisterRegion(string regionName, ContentControl container);
}

public class RegionManager : IRegionManager
{
    private readonly Dictionary<string, ContentControl> _regions = new();
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<RegionManager> _logger;

    public RegionManager(IServiceProvider serviceProvider, ILogger<RegionManager> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    public void RegisterRegion(string regionName, ContentControl container)
    {
        _regions[regionName] = container;
        _logger.LogInformation("リージョン '{RegionName}' が登録されました", regionName);
    }

    public void Navigate(string regionName, Type viewType)
    {
        if (!_regions.TryGetValue(regionName, out var region)) return;

        try
        {
            // 現在のビューのクリーンアップ
            if (region.Content is FrameworkElement currentView && 
                currentView.DataContext is INavigationAware currentAware)
            {
                currentAware.OnNavigatedFrom();
            }

            // 新しいビューを作成
            var view = _serviceProvider.GetRequiredService(viewType) as FrameworkElement;
            
            // 新しいビューの初期化
            if (view?.DataContext is INavigationAware newAware)
            {
                newAware.OnNavigatedTo();
            }

            region.Content = view;
            _logger.LogInformation("'{ViewType}' にナビゲート完了", viewType.Name);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ナビゲーションエラー");
        }
    }
}

public interface INavigationAware
{
    void OnNavigatedTo();
    void OnNavigatedFrom();
}
```

### RegionManagerExtensions.cs

```csharp
// Shared/UI/Navigation/RegionManagerExtensions.cs
using System;
using System.Windows;
using System.Windows.Controls;

namespace MyRegionApp.Shared.UI.Navigation;

public static class RegionManagerAttachedProperties
{
    public static readonly DependencyProperty RegionNameProperty =
        DependencyProperty.RegisterAttached(
            "RegionName", typeof(string), typeof(RegionManagerAttachedProperties),
            new PropertyMetadata(null, OnRegionNameChanged));

    public static readonly DependencyProperty RegionManagerProperty =
        DependencyProperty.RegisterAttached(
            "RegionManager", typeof(IRegionManager), typeof(RegionManagerAttachedProperties));

    public static string GetRegionName(DependencyObject obj) => (string)obj.GetValue(RegionNameProperty);
    public static void SetRegionName(DependencyObject obj, string value) => obj.SetValue(RegionNameProperty, value);
    
    public static IRegionManager GetRegionManager(DependencyObject obj) => (IRegionManager)obj.GetValue(RegionManagerProperty);
    public static void SetRegionManager(DependencyObject obj, IRegionManager value) => obj.SetValue(RegionManagerProperty, value);

    private static void OnRegionNameChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is ContentControl control && e.NewValue is string regionName)
        {
            var manager = GetRegionManager(control);
            if (manager != null)
            {
                manager.RegisterRegion(regionName, control);
            }
            else
            {
                control.Loaded += (s, args) => GetRegionManager(control)?.RegisterRegion(regionName, control);
            }
        }
    }
}
```

## 🎨 ステップ5: Views作成

### MainWindow.xaml

```xml
<Window x:Class="MyRegionApp.Views.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:nav="clr-namespace:MyRegionApp.Shared.UI.Navigation"
        Title="RegionManager Demo" Height="400" Width="600">
    
    <DockPanel nav:RegionManagerAttachedProperties.RegionManager="{Binding RegionManager}">
        
        <StackPanel DockPanel.Dock="Top" Orientation="Horizontal" HorizontalAlignment="Center" Margin="10">
            <Button Content="ホーム" Command="{Binding NavigateToHomeCommand}" Margin="5"/>
            <Button Content="設定" Command="{Binding NavigateToSettingsCommand}" Margin="5"/>
        </StackPanel>
        
        <ContentControl nav:RegionManagerAttachedProperties.RegionName="MainRegion" Margin="10"/>
        
    </DockPanel>
</Window>
```

### HomeView.xaml

```xml
<UserControl x:Class="MyRegionApp.Views.HomeView"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
    <Grid Background="LightBlue">
        <TextBlock Text="{Binding Title}" FontSize="24" HorizontalAlignment="Center" VerticalAlignment="Center"/>
    </Grid>
</UserControl>
```

### SettingsView.xaml

```xml
<UserControl x:Class="MyRegionApp.Views.SettingsView"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
    <Grid Background="LightCoral">
        <TextBlock Text="{Binding Title}" FontSize="24" HorizontalAlignment="Center" VerticalAlignment="Center"/>
    </Grid>
</UserControl>
```

## 🧠 ステップ6: ViewModels作成

### MainWindowViewModel.cs

```csharp
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MyRegionApp.Shared.UI.Navigation;
using MyRegionApp.Views;

namespace MyRegionApp.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    private readonly IRegionManager _regionManager;

    public IRegionManager RegionManager => _regionManager;

    public MainWindowViewModel(IRegionManager regionManager)
    {
        _regionManager = regionManager;
    }

    [RelayCommand]
    private void NavigateToHome() => _regionManager.Navigate("MainRegion", typeof(HomeView));

    [RelayCommand]
    private void NavigateToSettings() => _regionManager.Navigate("MainRegion", typeof(SettingsView));
}
```

### HomeViewModel.cs

```csharp
using CommunityToolkit.Mvvm.ComponentModel;
using MyRegionApp.Shared.UI.Navigation;

namespace MyRegionApp.ViewModels;

public partial class HomeViewModel : ObservableObject, INavigationAware
{
    [ObservableProperty]
    public partial string Title { get; set; } = "🏠 ホーム画面";

    public void OnNavigatedTo() => Title = $"🏠 ホーム画面 ({DateTime.Now:HH:mm:ss})";
    public void OnNavigatedFrom() { }
}
```

### SettingsViewModel.cs

```csharp
using CommunityToolkit.Mvvm.ComponentModel;
using MyRegionApp.Shared.UI.Navigation;

namespace MyRegionApp.ViewModels;

public partial class SettingsViewModel : ObservableObject, INavigationAware
{
    [ObservableProperty]
    public partial string Title { get; set; } = "⚙️ 設定画面";

    public void OnNavigatedTo() => Title = $"⚙️ 設定画面 ({DateTime.Now:HH:mm:ss})";
    public void OnNavigatedFrom() { }
}
```

## 🔧 ステップ7: コードビハインド

### MainWindow.xaml.cs

```csharp
using System.Windows;
using MyRegionApp.ViewModels;

namespace MyRegionApp.Views;

public partial class MainWindow : Window
{
    public MainWindow(MainWindowViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
```

### HomeView.xaml.cs

```csharp
using System.Windows.Controls;
using MyRegionApp.ViewModels;

namespace MyRegionApp.Views;

public partial class HomeView : UserControl
{
    public HomeView(HomeViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
```

### SettingsView.xaml.cs

```csharp
using System.Windows.Controls;
using MyRegionApp.ViewModels;

namespace MyRegionApp.Views;

public partial class SettingsView : UserControl
{
    public SettingsView(SettingsViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
```

## ⚙️ ステップ8: DI設定 (App.xaml.cs)

```csharp
using System;
using System.Windows;
using DryIoc;
using DryIoc.Microsoft.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MyRegionApp.Shared.UI.Navigation;
using MyRegionApp.ViewModels;
using MyRegionApp.Views;

namespace MyRegionApp;

public partial class App : Application
{
    private IServiceProvider _serviceProvider;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var services = new ServiceCollection();
        
        // ログ設定
        services.AddLogging(builder => builder.AddConsole().SetMinimumLevel(LogLevel.Information));
        
        // DryIocコンテナ設定
        var container = new Container().WithDependencyInjectionAdapter(services);

        // RegionManager登録
        container.Register<IRegionManager, RegionManager>(Reuse.Singleton);

        // ViewModels登録
        container.Register<MainWindowViewModel>(Reuse.Singleton);
        container.Register<HomeViewModel>(Reuse.Transient);
        container.Register<SettingsViewModel>(Reuse.Transient);

        // Views登録
        container.Register<MainWindow>(Reuse.Transient);
        container.Register<HomeView>(Reuse.Transient);
        container.Register<SettingsView>(Reuse.Transient);

        _serviceProvider = container.BuildServiceProvider();

        // MainWindow表示
        var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
        mainWindow.Show();
    }
}
```

## ▶️ ステップ9: 実行

```bash
dotnet run
```

## 🎉 完成！

これで基本的なRegionManagerアプリケーションが完成しました！

### 📱 動作確認

1. アプリケーションが起動する
2. 「ホーム」ボタンをクリック → ブルーの画面が表示
3. 「設定」ボタンをクリック → コーラルの画面が表示
4. 画面切り替え時に時刻が更新される（INavigationAware動作確認）

### 🔍 次のステップ

- より多くのViewを追加
- 複雑なナビゲーションロジック実装
- カスタムアニメーション追加
- パラメーター受け渡し機能拡張

## ❓ トラブルシューティング

### ビューが表示されない場合

1. **DI登録確認**: すべてのViewとViewModelがApp.xaml.csで登録されているか
2. **名前空間確認**: XAMLの`xmlns:nav`が正しいか
3. **ビルドエラー**: `dotnet build`でエラーがないか確認

### OnNavigatedToが呼ばれない場合

1. **INavigationAware実装**: ViewModelで正しく実装されているか
2. **DataContext設定**: ViewのコンストラクタでDataContextが設定されているか

### パフォーマンスが悪い場合

1. **ログレベル確認**: 過度なログ出力がないか
2. **メモリリーク**: 大量のビュー切り替え後の動作確認

---

🚀 **おめでとうございます！** RegionManagerを使った最初のアプリケーションが完成しました。