# tacho-graph-studio

タコグラフチャート画像処理のための Windows デスクトップアプリ **TachoGraphStudio**。

A3 スキャン画像（PDF/JPEG）から円盤チャートを自動分割し、背景除去・回転補正・名簿連携による文字入れを単一画面で行い、透過 PNG として保存する。[TachoGraphWizard](https://github.com/scottlz0310/TachoGraphWizard)（GIMP 3 プラグイン）の後継。

> **Status**: 開発初期（Phase 1: プロジェクト骨格）。動作するリリースはまだありません。

## ドキュメント

- [要件定義書](docs/tacho-graph-studio-requirements.md)
- [アーキテクチャ](docs/architecture.md)
- [UI モック](docs/ui-mock.html)

## 技術スタック

- C# / .NET 10 (LTS) + WinUI 3（Windows App SDK）
- OpenCvSharp（画像処理）
- Supabase（名簿の読み取り専用連携）
- MSIX + `.appinstaller`（配布・自動更新）

## インストール

自己署名証明書を使用しているため、初回インストール時に証明書のインポートが必要（管理者権限）。

1. [最新リリース](https://github.com/scottlz0310/tacho-graph-studio/releases/latest)から `Install-TachoGraphStudio.ps1` をダウンロード
2. 内容を確認の上、実行（非管理者のターミナルからでも可 — UAC プロンプトで自動昇格する）:

   ```powershell
   powershell -ExecutionPolicy Bypass -File .\Install-TachoGraphStudio.ps1
   ```

   署名証明書を `LocalMachine\TrustedPeople` にインポートし、`.appinstaller` 経由でアプリをインストールする。以後、新バージョンはアプリ起動時に自動チェックされる。

## 開発

必要環境: Windows 11 + .NET SDK（版は `global.json`）

```powershell
dotnet build TachoGraphStudio.slnx -c Release -p:Platform=x64   # ビルド
dotnet test tests/TachoGraphStudio.Core.Tests                   # テスト
dotnet format TachoGraphStudio.slnx --verify-no-changes         # フォーマット検証
```

### ローカル状態の初期化

開発中に設定・テンプレート・資格情報・キャッシュを初期状態へ戻す場合は `scripts/Reset-TachoGraphStudioState.ps1` を使う。対象は MSIX のアプリデータフォルダで、削除した範囲は次回起動時に作り直される。

```powershell
pwsh -File .\scripts\Reset-TachoGraphStudioState.ps1 -WhatIf                 # 削除対象の確認
pwsh -File .\scripts\Reset-TachoGraphStudioState.ps1                         # すべて削除
pwsh -File .\scripts\Reset-TachoGraphStudioState.ps1 -Scope Secrets, Cache   # 接続設定とキャッシュのみ
```

`-Scope` は `Settings`（画面設定・名簿フィルタ）/ `Templates`（チャート紙様式）/ `Secrets`（Supabase 接続設定）/ `Cache`（名簿・業者マスタ）/ `All`（既定）。アプリ起動中は終了時の自動保存で書き戻されるため実行を拒否する。

### リリース

1. 初回のみ: `scripts/New-SigningCertificate.ps1` で署名証明書を生成し、出力される値を GitHub Secrets（`SIGNING_CERTIFICATE_BASE64` / `SIGNING_CERTIFICATE_PASSWORD`）に登録する
2. 変更は CHANGELOG の `## [Unreleased]` に記録しておく
3. Actions の **Prepare Release** を手動で起動し、リリースする版（例: `0.3.2`）を指定する。`[Unreleased]` を確定した準備 PR（`chore(release): vX.Y.Z`）が作られる
4. 準備 PR をレビューして squash マージする。Release ワークフローが tag と draft Release を作り、署名済み MSIX・`.appinstaller`・公開証明書・インストールスクリプトを添付し、Release から再取得して SHA-256 を照合したうえで公開する。失敗したときは、同じ実行で「Re-run failed jobs」を使う（タグを手で切り直さない）

## License

[MIT](LICENSE)
