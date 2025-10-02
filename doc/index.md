# ドキュメント目次

このプロジェクトのドキュメント一覧です。レベル別に整理されているので、目的に応じて適切なドキュメントを選択してください。

## 📚 ドキュメント構成

### 🌟 はじめに
- **[README.md](../README.md)** - プロジェクト概要とクイックスタート

### 🎓 学習者向け
- **[CommunityToolkit.Mvvm サンプル](communitytoolkit-mvvm-sample.md)** - Qiita記事形式の詳細チュートリアル
  - 対象: .NET/WPF初心者〜中級者
  - 内容: ステップバイステップの実装ガイド
  - 時間: 読了約30分、実装約2時間

### 🔧 開発者向け
- **[技術詳細解説](technical-details.md)** - 上級者向け技術仕様
  - 対象: 上級開発者、アーキテクト
  - 内容: Source Generator、DI統合、パフォーマンス分析
  - 時間: 読了約45分

## 📖 読み方ガイド

### 🆕 初めての方
1. [README.md](../README.md) でプロジェクト概要を把握
2. [CommunityToolkit.Mvvm サンプル](communitytoolkit-mvvm-sample.md) で実装方法を学習
3. 実際にコードを動かしてみる

### 🏃‍♂️ 既存のMVVM経験者
1. [CommunityToolkit.Mvvm サンプル](communitytoolkit-mvvm-sample.md) の「コード量比較」を確認
2. プロジェクトを実行して違いを体感
3. [技術詳細解説](technical-details.md) で深い理解を得る

### 🎯 技術採用検討者
1. [技術詳細解説](technical-details.md) のパフォーマンス比較を確認
2. [CommunityToolkit.Mvvm サンプル](communitytoolkit-mvvm-sample.md) のメリット・デメリットを評価
3. サンプルコードで実装コストを見積もり

## 🔍 トピック別インデックス

### CommunityToolkit.Mvvm
- **基本概念**: [サンプル記事](communitytoolkit-mvvm-sample.md#communitytoolkitmvvmの威力)
- **Source Generator**: [技術詳細](technical-details.md#source-generatorの仕組み)
- **パフォーマンス**: [技術詳細](technical-details.md#パフォーマンス比較)

### C#13新機能
- **部分プロパティ**: [サンプル記事](communitytoolkit-mvvm-sample.md#-communitytoolkitmvvm--c13), [技術詳細](technical-details.md#c13-部分プロパティの詳細)
- **制約と制限**: [技術詳細](technical-details.md#制約と制限)

### DIコンテナ
- **DryIoc統合**: [サンプル記事](communitytoolkit-mvvm-sample.md#️-diコンテナ設定のポイント), [技術詳細](technical-details.md#dryiocとmicrosoftextensionsdependencyinjectionの統合)
- **パフォーマンス比較**: [技術詳細](technical-details.md#パフォーマンス比較)

### エラーハンドリング
- **3層防御**: [技術詳細](technical-details.md#3層防御システム)
- **実装例**: [サンプル記事](communitytoolkit-mvvm-sample.md#ステップ4-アプリケーション起動とdi設定)

### ログシステム
- **NLog設定**: [サンプル記事](communitytoolkit-mvvm-sample.md#ステップ5-設定ファイル)
- **構造化ログ**: [技術詳細](technical-details.md#構造化ログの活用)

### テスト戦略
- **単体テスト**: [技術詳細](technical-details.md#viewmodelの単体テスト例)
- **統合テスト**: [技術詳細](technical-details.md#di統合テスト例)

### 拡張性
- **設計パターン**: [技術詳細](technical-details.md#拡張可能な設計パターン)
- **将来計画**: [技術詳細](technical-details.md#将来の拡張計画)

## 📋 チェックリスト

### 学習完了の目安

#### 🎓 基礎レベル
- [ ] CommunityToolkit.Mvvmの基本概念を理解
- [ ] [ObservableProperty]と[RelayCommand]の使い方を把握
- [ ] サンプルアプリケーションをビルド・実行できる
- [ ] 従来のMVVMとの違いを説明できる

#### 🔧 実践レベル
- [ ] 新しいViewModel/Viewを追加できる
- [ ] DIコンテナにサービスを登録できる
- [ ] appsettings.jsonで設定を管理できる
- [ ] ログ出力とエラーハンドリングを実装できる

#### 🏗️ 上級レベル
- [ ] Source Generatorの仕組みを理解
- [ ] DryIocの高度な機能を活用できる
- [ ] パフォーマンス最適化手法を適用できる
- [ ] テスト戦略を立案・実装できる

### プロジェクト適用チェックリスト

#### 📋 技術検証
- [ ] .NET 9.0の利用可否確認
- [ ] C#13プレビュー機能の利用可否確認
- [ ] CommunityToolkit.Mvvmのライセンス確認
- [ ] 既存コードベースとの互換性確認

#### 🎯 要件適合性
- [ ] プロジェクト規模とのマッチング確認
- [ ] チームスキルレベルとの適合性確認
- [ ] パフォーマンス要件との適合性確認
- [ ] 保守性要件との適合性確認

#### 🚀 導入準備
- [ ] 開発環境のセットアップ
- [ ] チーム向け技術勉強会の実施
- [ ] コーディング規約の策定
- [ ] テスト戦略の確立

## 🔗 外部リソース

### 公式ドキュメント
- [CommunityToolkit.Mvvm 公式](https://docs.microsoft.com/en-us/dotnet/communitytoolkit/mvvm/)
- [.NET 9.0 新機能](https://docs.microsoft.com/en-us/dotnet/core/whats-new/dotnet-9)
- [C#13 新機能](https://docs.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-13)

### 学習リソース
- [WPF チュートリアル](https://docs.microsoft.com/en-us/dotnet/desktop/wpf/)
- [MVVM パターン解説](https://docs.microsoft.com/en-us/xamarin/xamarin-forms/enterprise-application-patterns/mvvm)
- [依存性注入パターン](https://docs.microsoft.com/en-us/dotnet/core/extensions/dependency-injection)

### コミュニティ
- [.NET Community](https://dotnet.microsoft.com/platform/community)
- [WPF GitHub](https://github.com/dotnet/wpf)
- [CommunityToolkit GitHub](https://github.com/CommunityToolkit/dotnet)

---

📝 **ドキュメントの改善提案やご質問がありましたら、Issuesでお知らせください！**