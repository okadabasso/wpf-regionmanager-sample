# CommunityToolkit.Mvvm WPF Sample

[![.NET](https://img.shields.io/badge/.NET-9.0-blue.svg)](https://dotnet.microsoft.com/download/dotnet/9.0)
[![C#](https://img.shields.io/badge/C%23-13.0%20preview-orange.svg)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![License](https://img.shields.io/badge/license-MIT-green.svg)](LICENSE)

.NET 9.0とC#13プレビュー機能を使用した、CommunityToolkit.MvvmによるモダンなWPFアプリケーションのサンプルプロジェクトです。

## 🚀 特徴

- **最新技術**: .NET 9.0 + C#13プレビュー機能
- **MVVM**: CommunityToolkit.Mvvmによる効率的な実装
- **高性能DI**: DryIocコンテナによる最適化
- **企業級ログ**: NLogによる構造化ログ
- **例外処理**: 包括的なエラーハンドリング
- **設定管理**: appsettings.jsonによる外部化

## 📋 前提条件

- **.NET 9.0 SDK** (プレビュー版)
- **Visual Studio 2022** (17.8以降) または **VS Code**
- **Windows 10/11**

## 🛠️ セットアップ

### 1. リポジトリのクローン

```bash
git clone <repository-url>
cd DraggableAppSample2
```

### 2. 依存関係の復元

```bash
dotnet restore
```

### 3. ビルドと実行

```bash
dotnet build
dotnet run --project WpfExperimental1
```

## 📁 プロジェクト構造

```
WpfExperimental1/
├── App.xaml                    # アプリケーション定義
├── App.xaml.cs                 # DIコンテナ設定・例外ハンドリング
├── appsettings.json            # 設定ファイル
├── ViewModels/
│   └── MainWindowViewModel.cs  # C#13部分プロパティ活用ViewModel
├── Views/
│   ├── MainWindow.xaml         # メインビュー
│   └── MainWindow.xaml.cs      # コードビハインド
└── WpfExperimental1.csproj     # プロジェクトファイル
doc/
├── communitytoolkit-mvvm-sample.md  # Qiita記事（技術解説）
├── technical-details.md             # 技術詳細解説
└── README.md                         # このファイル
```

## 🔧 技術スタック

| 技術 | バージョン | 用途 |
|------|------------|------|
| .NET | 9.0 | フレームワーク |
| C# | 13.0 (preview) | 言語機能（部分プロパティ） |
| WPF | - | UIフレームワーク |
| CommunityToolkit.Mvvm | 8.4.0 | MVVMパターン |
| DryIoc | 6.2.0 | 高性能DIコンテナ |
| NLog | 6.0.4 | 構造化ログ |
| Microsoft.Extensions.* | 9.0.9 | 設定・ログ基盤 |

## 💡 サンプルコード

### C#13部分プロパティ + CommunityToolkit.Mvvm

```csharp
public partial class MainWindowViewModel : ObservableObject
{
    [ObservableProperty]
    public partial string Title { get; set; } = "Hello, World!";

    [RelayCommand]
    private void ClickMe()
    {
        Title = "You clicked me!";
        _logger.LogInformation("Title changed to: {Title}", Title);
    }
}
```

### DryIoc + Microsoft.Extensions統合

```csharp
private void BuildServiceProvider()
{
    var services = new ServiceCollection();
    services.AddSingleton<IConfiguration>(_configuration);
    services.AddLogging(builder => builder.AddNLog());
    
    var container = new Container(rules => rules.With(propertiesAndFields: PropertiesAndFields.Auto))
        .WithDependencyInjectionAdapter(services);
    
    container.Register<MainWindowViewModel>(Reuse.Singleton);
    container.Register<MainWindow>(Reuse.Transient);

    _serviceProvider = container.BuildServiceProvider();
}
```

## 📊 パフォーマンス

### コード削減効果

| 実装方法 | 行数 | 削減率 |
|---------|------|--------|
| 従来のMVVM | ~150行 | - |
| CommunityToolkit.Mvvm | ~40行 | **73%削減** |

### DIコンテナ性能

| 操作 | DryIoc | Microsoft.Extensions.DI |
|------|--------|------------------------|
| サービス解決 | 🚀 最高速 | 🐢 標準 |
| メモリ使用量 | 🟢 最小 | 🟡 標準 |

## 🧪 テスト

```bash
# 単体テスト実行（今後追加予定）
dotnet test

# カバレッジレポート生成
dotnet test --collect:"XPlat Code Coverage"
```

## 📚 ドキュメント

詳細な技術解説は以下のドキュメントを参照してください：

- **[Qiita記事](doc/communitytoolkit-mvvm-sample.md)**: 初心者向け実装ガイド
- **[技術詳細](doc/technical-details.md)**: 上級者向け技術解説

## 🔄 開発ワークフロー

### ブランチ戦略

- `main`: 安定版
- `develop`: 開発版
- `feature/*`: 機能追加
- `hotfix/*`: 緊急修正

### コミット規約

```
feat: 新機能追加
fix: バグ修正
docs: ドキュメント更新
style: コードフォーマット
refactor: リファクタリング
test: テスト追加・修正
chore: その他の変更
```

## 🚧 今後の拡張予定

- [ ] **単体テスト**: xUnit + Moq
- [ ] **統合テスト**: TestHost
- [ ] **UI テスト**: Appium
- [ ] **Material Design**: Material Design In XAML
- [ ] **多言語対応**: リソース外部化
- [ ] **テーマシステム**: Light/Dark モード
- [ ] **プラグイン**: MEF による拡張
- [ ] **CI/CD**: GitHub Actions

## 🤝 コントリビューション

1. このリポジトリをフォーク
2. 機能ブランチを作成 (`git checkout -b feature/AmazingFeature`)
3. 変更をコミット (`git commit -m 'feat: Add some AmazingFeature'`)
4. ブランチにプッシュ (`git push origin feature/AmazingFeature`)
5. プルリクエストを作成

## 📄 ライセンス

このプロジェクトはMITライセンスの下で公開されています。詳細は [LICENSE](LICENSE) ファイルを参照してください。

## 📞 サポート

- **Issues**: [GitHub Issues](../../issues)
- **Discussions**: [GitHub Discussions](../../discussions)
- **Wiki**: [プロジェクトWiki](../../wiki)

## 🙏 謝辞

- [CommunityToolkit.Mvvm](https://github.com/CommunityToolkit/dotnet) チーム
- [DryIoc](https://github.com/dadhi/DryIoc) 開発者
- [NLog](https://github.com/NLog/NLog) コミュニティ

---

⭐ このプロジェクトが役に立った場合は、スターを付けてください！