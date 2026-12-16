# Changelog

このプロジェクトの特筆すべき変更はすべてこのファイルに記録する。

フォーマットは [Keep a Changelog](https://keepachangelog.com/ja/1.1.0/) に基づき、バージョニングは [Semantic Versioning](https://semver.org/spec/v2.0.0.html) に従う。

## [Unreleased]

### Added

- 共有 lint（`scottlz0310/.github` の `workflow-lint` と `data-lint`）を、commit 時（lefthook）と CI に導入した。ワークフローの構文と意味、JSON / YAML の構文を検査する。
- `.gitattributes` を追加し、改行を LF に固定した（Windows でも作業ツリーを LF でチェックアウトする）。`.editorconfig` に `end_of_line = lf` を指定し、`dotnet format` も LF を期待するようにした。

### Changed

- `.gitignore` に `.env.*`（`.env.example` は除く）を追加し、`.env.production` などの環境変数ファイルを誤ってコミットしないようにした。
- .NET SDK の版を、ワークフローの直書き（`dotnet-version`）から `global.json` に移した。CI は `global-json-file` で同じ版を入れる。ローカルの `dotnet` も、`global.json` の版（11.0.101 以上の同じ機能バンド）を使う。

## [0.4.0] - 2026-12-09

### Added

- App/Core: 名簿テーブル各列の幅調整を `app-state.json` へ永続化して次回起動時に復元できるようにし、セルへのマウスオン時に全文を ToolTip でポップアップ表示するようにした。あわせて、選択円盤の変更（「確定保存して次へ」等）に合わせてサムネイル列が自動スクロール追従するようにした（#198）
- App: メタデータエディタに「機械名」（`VehicleType`）の手修正欄を追加し、プレビューおよび本合成へリアルタイム反映されるようにした（#194）
- App/Core: 名簿テーブルに「機械名」（機械台帳の備考欄 `vehicle_type`）列を追加し、キーワード検索の対象にも含めた。従来の細目列（`detail`）のヘッダーは「機材種」へ変更した（#194）
- App: 名簿サイドバーに「DB同期」ボタンと最終同期時刻の表示を追加し、起動中でも手動で Supabase から最新の名簿・業者一覧を再取得できるようにした（#194）

### Changed

- App/Core: メイン画面を独立 5 ペイン構成（名簿・サムネイル・円盤プレビュー・回転補正・手書き/保存）へ刷新し、円盤プレビューと回転補正スライダーの高さをウィンドウ下端まで最大化した。全ペイン境界にドラッグ可能なスプリッタを配置し、各ペイン幅を `app-state.json` へ永続化して次回起動時に画面幅へクランプしつつ復元するようにした（#196）
- App: 「処理対象日」のカレンダー選択をトップバーから下部メタデータエディタ左端へ移動し、個別の「印字日付」手修正欄とあわせて 2 段レイアウトへ整理した（#194）
- App: 出力先フォルダが未設定でも「確定保存して次へ」ボタンを有効とし、押下時に自動でフォルダ選択ダイアログを開いて設定後にそのまま保存へ進むようにした（#194）
- App/CI: Windows SDK ターゲットバージョンを `10.0.22621.0` から `10.0.26100.0` へ引き上げ、`Directory.Build.props` へ集約した。あわせて `renovate.json` に `customManagers` を追加し、`Directory.Build.props` と `Package.appxmanifest` の Windows SDK バージョンを `Microsoft.Windows.SDK.NET.Ref`（GA）に連動して自動追跡するようにした（[#191](https://github.com/scottlz0310/tacho-graph-studio/pull/191) 対応）
- CI: リリースを release-automate 経由に移行した。手動の Prepare Release が `chore(release): vX.Y.Z` の準備 PR（CHANGELOG の確定）を作り、そのマージで release.yml が draft の Release とタグを作成する。MSIX のビルド・署名、成果物の添付、Release からの再取得による SHA-256 照合を経て、Release を公開する。タグの手動 push による発行は廃止した。CHANGELOG には release-automate が要求する `## [Unreleased]` 見出しと比較リンクを追加した（#164）
- `renovate.json` の `extends` から、中央プリセットで解除済みの非推奨プリセット（`options/automerge`・`options/schedule`・`options/security`）への参照を削除した。スケジュール・待機期間・自動マージ等は中央側で既に解除されているため更新の挙動は変わらず、Dependency Dashboard の警告表示が消える。

### Fixed

- .NET 11 SDK の `dotnet format analyzers` で `CsWinRT1032` となるコレクション式（`IReadOnlyList<T>` / `IEnumerable<T>` への暗黙変換）を明示的な配列式へ修正した（[#171](https://github.com/scottlz0310/tacho-graph-studio/pull/171) 対応）

## [0.3.1] - 2026-09-09

利用者向けの機能変更を含まない保守リリース。`MainWindow.xaml.cs` に混在していた判断ロジック（ウィンドウ配置の復元、アプリ状態の保存・復元、更新後の変更点表示、名簿パネルの絞り込みとジャンプ）をテスト可能なクラスへ切り出し、テストを 88 件追加した。動作は v0.3.0 と同じ。

### Changed

- App: 名簿パネルのシーズン絞り込みの Tag 変換を `RosterSeasonTag` へ、管理番号ジャンプ後のスクロール先行番号の解決を `RosterViewModel.JumpToControlNumber` の戻り値へ切り出し、テストを追加した。動作は従来と同じ（#137）
- App/Core: 更新後の変更点表示で「何もしない / 基準バージョンのみ記録 / 変更点を表示」を決める判断を `MainWindow.xaml.cs` から `UpdateNotesVersionPolicy.Plan` へ切り出し、記録用のバージョン整形も `UpdateNotesVersionPolicy.FormatVersion` へ集約した。変更履歴ファイルの読み込みは表示が必要なときだけに限定される。動作は従来と同じ（#137）
- App: アプリ状態への書き出し（`StageViewModel.CaptureInto`）と、保存のきっかけにする対象プロパティの判定（`StageViewModel.IsPersistedProperty`）を `MainWindow.xaml.cs` から切り出し、両者が対応していることをテストで固定した。動作は従来と同じ（#137）
- App: アプリ状態の復元ルール（出力先の存在確認・出力 DPI の選択肢判定・範囲外の画像処理設定の握り潰し）を `MainWindow.xaml.cs` から `StageViewModel.RestoreFrom` へ、サイドバー幅の判定を `AppStateRestore.ResolveSidebarWidth` へ切り出し、テストを追加した。動作は従来と同じ（#137）
- App: ウィンドウ配置の復元先の算出（保存値の妥当性判定と作業領域へのクランプ）を `MainWindow.xaml.cs` から `WindowPlacementTracker.ResolveRestoreBounds` へ切り出し、テストを追加した。作業領域の解決（WinUI の `DisplayArea`）は呼び出し側に残す。動作は従来と同じ（#137）

## [0.3.0] - 2026-09-09

チャート紙の検出を利用者が調整できるようにしたリリース。前景判定しきい値・切り出し余白・アルファ円マージンを設定画面から変更し、検出プレビューで結果を確認しながら追い込めるようになった。あわせて回転補正をカーソルキーで 0.1 度単位に微調整できるようにし、表示倍率が 100% 以外の環境で PDF のレンダリング DPI がずれる不具合を修正している。

### Added

- App: 回転補正（FR-06）のカーソルキー操作を 1 回押下 0.1 度に細かくし、押しっぱなしの連続押下では段階的に加速して 1 ステップ 5 度で頭打ちにした。キーを離すと初期ステップへ戻る。マウスドラッグ（0.5 度）より細かく角度を決められ、大きく回すときも押下回数が増えない（#133）
- App: 設定画面の検出プレビューの視認性を改善。設定ウィンドウの既定の高さを 720 → 1000 に広げ、切り出し余白とアルファ円マージンを横並びにして縦を確保し、既定サイズでもスクロールなしでプレビュー画像・検出枚数・凡例が見えるようにした。プレビュー画像はウィンドウ幅に追従して拡大し（等倍を超えないよう上限 1280）、描画解像度も長辺 640 → 1280 へ引き上げた（#131）
- App/Core: 設定画面の「画像処理」に検出プレビューを追加。直近に取り込んだシートを縮小表示し、切り出し範囲・アルファ円・中心を重ねて、しきい値・切り出し余白・アルファ円マージンの変更を 300ms のデバウンス後に反映する。連続変更時は実行中の検出をキャンセルし、古い結果で最新結果を上書きしない。検出は本処理と同じ設定解決（`ImageProcessingOptionsResolver`）・検出ロジック（`SheetSplitter.Detect`）・アルファ円（`DiscAlphaCircle`）を通すため、保存後の再処理と同じ結果になる（FR-03、#126）
- App/Core: チャート紙検出の前景判定しきい値・切り出し余白・アルファ円マージンを設定画面の「画像処理」から調整し、アプリ状態として永続化できるようにした。Hough 円検出にも前景判定しきい値を反映する。設定画面は内容を確認しやすいリサイズ可能な独立ウィンドウとし、既定値への復元と、直近に取り込んだシートを変更後の設定で再処理する導線も追加（FR-03、FR-22、#125）
- 開発者向けのローカル状態初期化スクリプト `scripts/Reset-TachoGraphStudioState.ps1` を追加。MSIX のアプリデータフォルダから設定・テンプレート・資格情報・キャッシュを `-Scope` 単位で削除する。アプリ起動中は終了時の自動保存で書き戻されるため実行を拒否し、`-WhatIf` で削除対象を確認できる

### Fixed

- App: 名簿パネルの「Supabase 未接続」から開く「設定を開く」が、トップバーの「設定」と同じハンドラを共有していたため「画像処理」タブで開いていた問題を修正。未接続の解消が目的の導線なので「Supabase 接続」タブを選択した状態で開く（#132）
- App: Windows の表示倍率が 100% 以外の場合、`Windows.Data.Pdf` の DIP 指定へシステムDPIが重ねて適用され、600 DPI のPDFが実際には900 DPI（150%環境）でレンダリングされていた問題を修正。プロセスのシステムDPIで描画サイズを補正し、規格径による検出・127mm固定切り出しが表示倍率や異なる倍率のモニター間移動に依存しないようにした（#125）

## [0.2.0] - 2026-08-27

Supabase のログインをメールアドレス入力から業者コード選択へ切り替えたリリース。接続設定ダイアログで `login_vendors` から業者一覧を取得して選択する方式になり、保存済みの資格情報は自動で移行される。あわせて業者選択まわりの不具合 2 件を修正している。

### Changed

- Supabase の接続設定は URL・AnonKey の入力を維持したまま、ログイン用業者一覧（`login_vendors`）を取得して業者コードを選択する方式へ変更。Supabase Auth のメールアドレスは machinery-report-system と共通の規則で業者コードから導出し、公開 repo・CI成果物へ接続先の実値は埋め込まない
- Codecov のレポート全体（patch に加えて project カバレッジ・ファイルビュー）から接続設定ダイアログの UI イベント境界を除外するように変更。`MainWindow.xaml.cs` は接続・資格情報ロジックを含むため除外対象から外し、今後のカバレッジ劣化を可視化する（#120）

### Fixed

- 業者選択ドロップダウンで、`login_vendors` の `display_name` が null / 空文字の行が空欄表示になり業者を識別できなかった問題を修正。表示名が空の場合は業者コードを表示する（#118）
- 業者コードに大文字を含む場合に、DPAPI v2 → v3 移行後の接続設定ダイアログで保存済み業者の選択が復元されなかった問題を修正。`TryGetVendorCode` は業者コードの大小文字を保存し、ドメイン部のみ大小文字非依存で照合する（#119）

## [0.1.7] - 2026-08-15

PNG 書き出し DPI の選択、更新後の変更点表示、認証済み経路での名簿・業者マスタ読み取り、PDF テスト後片付けを含むリリース。

### Added

- **PNG 書き出し DPI の選択**（#101）。100 / 200 / 300 / 600dpi を選べるようにし、PDF 入力では600dpi基準の取り込み・検出を維持したまま保存時に縮小する。PDF の出力には `pHYs` を付与して実寸配置を保ち、DPI 不明の画像入力では選択値の倍率だけを適用して `pHYs` は付与しない。選択値はアプリ状態へ保存する
- **更新後の変更点ダイアログ**（#100）。パッケージ更新後の初回起動時に、前回表示以降の CHANGELOG を一度だけ表示する。新規インストールでは現在バージョンだけを記録し、変更点は表示しない

### Changed

- **名簿・業者マスタの読み取りを anon キーから認証済み（JWT）経路へ移行**（#107）。machinery-report-system が業務マスタの匿名読み取りを廃止する（同 #572）ため、移行しないと名簿連携が権限エラーで停止する。`machine_picklist` は運転者名を含み、本アプリが anon のまま残ると向こうの目的も達成できない
  - `Core.Auth`: `ISupabaseSession` と `SupabasePasswordSession` を追加。起動時に `auth/v1/token?grant_type=password` でサインインし、access token を期限まで（60 秒のマージン付きで）再利用する。失効時は refresh token で更新し、refresh token も拒否された場合は保存済みのパスワードで再サインインする
  - `Core.Roster`: `PostgRestRosterClient` / `PostgRestVendorClient` は anon キーではなく `ISupabaseSession` を受け取り、`Authorization` に access token、`apikey` に anon キーを送る。401/403 のときは token 失効の可能性があるため一度だけ token を取り直して再送する。読み取り専用（FR-09）は維持
  - 認証エラーは `SupabaseAuthenticationException` として名簿パネルへ理由を表示する。ネットワーク不通（`HttpRequestException`）は従来どおりオフラインキャッシュへフォールバックし、認証失敗と区別する
  - `Core.Settings`: `SupabaseCredentials` にメールアドレス・パスワードを追加。接続確認は `IsValidAsync`（真偽値）から `ValidateAsync`（`SupabaseConnectionResult`）へ変更し、認証失敗・権限不足・接続不可を利用者へ区別して表示する
  - `SupabasePasswordSession` は**破棄を必要としない設計**とした。token 取得中（gate 保持中）にウィンドウ終了や接続設定の切替で破棄されると `finally` の `SemaphoreSlim.Release` が `ObjectDisposedException` になるが、同期の `Closed` ハンドラから呼ばれるため取得の完了を待てない。`SemaphoreSlim` の破棄が必要なのは `AvailableWaitHandle` を使った場合だけで、本クラスは触っていない
  - App: 秘匿ストア（DPAPI）のフォーマットを version 2 へ更新。**保存済みの version 1 は読み込まず「接続設定が無効」として再入力を促す**。どのみちアカウントの入力が必須なため、移行専用の分岐は設けない

### Fixed

- **既存インストールへの更新後の変更点表示**（#100フォローアップ）。`LastShownVersion` を持たない既存のアプリ状態を新規インストールと区別し、v0.1.6 からの更新でも変更点を表示するようにした
- **WindowsPdfRasterizerTests の後片付け**（#109）。Windows.Data.Pdf の一時的なファイルロックと競合した場合に、短いリトライ後にベストエフォートで一時ディレクトリを削除するようにした

## [0.1.6] - 2026-07-26

白地に淡い色で印字されたチャート紙が検出されない問題を修正したリリース。円盤の判定を充填率から**規格径**にもとづく方式へ切り替え、実スキャン 3 シートでの検出が 4/5・2/3・0/1 枚から 5/5・3/3・1/1 枚になった。あわせて App Installer のカスタム UX を追加している。

### Added

- App: **App Installer のカスタム UX** を追加（#92 第一弾）。`MSIX.AppInstaller.Data/MSIXAppInstallerData.xml` をパッケージへ同梱し、アクセントカラー（`#2a1250`）・ウィンドウタイトルへのアプリ名表示・ロゴを設定する。ロゴ用に `Assets/InstallerLogo.png`（400x400）を生成対象に追加した。App Installer は MRT のリソース修飾子を参照せず指定パスの 1 枚を全 DPI でリサイズするため、scale 修飾子を持たない単独ファイルとして出力する。原画は非正方形のため、不透明な内容の外接矩形へ切り詰めたうえで縦横比を保って正方形へ収める（そのまま渡すと円が歪む）。`BackgroundColor` は設定していない。App Installer に文字色を指定する要素がなく、暗い背景では文字が読めなくなる恐れがあるため
- `Core.Imaging`: 他の候補に完全に含まれる領域を円盤候補から除外するようにした（#91）。円盤の内側の印刷リングが独立した候補として残ることがあり、実測では A4 単票（円盤 1 枚）に対し直径 2967px の円盤に加えて 1911px の内側リングを検出していた。DPI が既知なら規格径の上限で落ちるが、DPI 不明時は最小サイズしか課せない。円盤同士は重ならないため、包含関係にある領域は円盤ではないと判定できる
- App: PDF 以外のファイルを取り込んだときに **`InfoBar` で注意喚起**するようにした（#91）。画像ファイルは解像度情報を持たないためチャート紙の実寸法を推定できず、規格径にもとづく検出・固定サイズ切り出し・Hough 補完のいずれも働かない。取り込み開始時に表示し、PDF で取り込み直す判断ができるようにする
- `Core.Imaging`: **Hough 円検出による取りこぼしの補完**を追加（#91）。連結成分は外周リングが途切れず繋がっていることを前提にするが、印字が薄いと分断されて断片が最小サイズに届かない。Hough は勾配を見るため連結性を要求しないので、連結成分の候補と中心距離で重複排除したうえで統合する。1 枚も取れないケースに限らず**通常の円盤と薄い円盤が混在するシートでも薄い方だけが例外もなく欠落する**ため、常に実行する。半径の探索範囲は規格径（123mm / 125mm ±10%）で厳しく絞る。範囲を緩めると誤検出が激増し、実測では円盤 5 枚のシートに対し 15 個を検出した。DPI 不明時は規格径を計算できないため実行しない

### Changed

- `Core.Imaging`: 円盤の切り出しを検出サイズ基準から**規格サイズ固定**へ変更（#91）。検出される bbox は前景判定のしきい値によるインクのにじみで ±1mm 程度ぶれるが、チャート紙の直径は規格で固定されているため、検出サイズではなく規格値で切る方が出力が安定する。切り出しは直径 125mm に片側 1mm の余白を足した **127mm**（600dpi でちょうど 3000px）。シート外へはみ出す場合も切り縮めず不足分を白で埋めるため、**円盤は常に画像中心に来る**
- `Core.Imaging`: 円盤の中心を bbox 中心から**外周輪郭への楕円フィット**に変更（#91）。しきい値を振ったときの中心のブレは実測で bbox 中心の ±2.4〜5.7px に対し ±0.2〜0.8px と 1 桁改善する。線画の円盤では稀にフィットが外れるため、**その中心で検出領域が切り出しに収まるか**を確認してから採用する。切り出しの余白は片側 1mm しかなく、経験的な許容割合では円盤の外周を切り落とす中心を通してしまうため、余白そのものを基準にしている。収まらない場合は bbox 中心へフォールバックし、欠損を四方へ均等に分ける
- `Core.Imaging`: 背景除去を楕円フィットから**円アルファマスク**へ変更（#91）。従来は `BackgroundRemover` が自前で前景マスクを作り `Cv2.FitEllipse` で円盤を再検出していたが、白地に線画で印字されたチャート紙では前景がリング状にしか出ずフィットが不安定になる。円盤の形と位置は分割の時点で確定しているため、`DiscImage` が中心と直径を持ち回り、背景除去はその円を描くだけにした。これに伴い `BackgroundRemovalOptions.Threshold` は不要になり削除した
- `Core.Imaging`: DPI 不明時（JPEG 入力等）は想定径を計算できないため、従来どおり最小サイズ 1000px のみで判定し、bbox + `PaddingPx` で切り出す。この経路では規格径による上限も固定サイズ切り出しも効かない

### Removed

- `Core.Imaging`: `BackgroundRemovalOptions.Threshold` を削除（#91）。背景除去が前景判定を行わなくなったため未使用になった。分割に成功した円盤が背景除去の検出で失敗する経路もなくなった

### Fixed

- `Core.Imaging`: 白地に淡い色で印字されたチャート紙（未記入の Task-Meter 等）が円盤として検出されない問題を修正（#91）。実スキャン 3 シート（円盤 11 枚）で検出は 4/5・2/3・0/1 枚に留まり、A4 単票では例外でシート全体が失敗していた。原因は 2 つで、いずれも「円盤は塗り潰された塊として写る」という前提に依存していた
  - `MinFillRatio`（成分面積 ÷ bbox 面積の下限 0.4）を**廃止**。塗り潰しの円盤は充填率 0.77 前後だが、線画で印字された円盤は 0.02〜0.15 まで下がり、スキャナ縁の黒帯による誤検出（0.013）と同オーダーになるため原理的に分離できない。代わりに**規格径による上下限**で判定する。チャート紙の直径は Task-Meter 125mm / Yazaki 123mm と固定であり、DPI が既知なら期待画素数が確定するため誤検出が入り込む余地が小さい。あわせて正円であることを利用した縦横比の判定（±10%）を保険として追加した
  - `Threshold` の既定値を 15 から 7 へ変更。淡い印字は一部が min(B,G,R) ≤ 240 の外にあり、外周スケールリングが分断されて連結成分が最小サイズに届かなかった

## [0.1.5] - 2026-07-26

アイコンとスプラッシュを刷新し、Windows のライト/ダークテーマに追従するようにしたパッチリリース。

### Added

- App: ライト/ダークテーマに応じたアイコン・スプラッシュの切り替えを追加（#88）。タスクバーの実寸アイコンは `altform-lightunplated` 派生を生成し、OS がリソース修飾子で切り替える。スプラッシュは MRT のリソース修飾子に theme が存在しないためテーマごとに別名で出力し（`SplashScreen` / `SplashScreenLight`）、起動時に `AppsUseLightTheme` とシステム DPI から選んで `SimpleSplashScreen.ShowSplashScreenImage` へ渡す。`ShowSplashScreenImage` は渡されたファイルをそのまま読み scale 解決を行わないため、倍率の選択もアプリ側で行う。解決に失敗した場合はマニフェスト定義（ダーク）を表示する従来動作にフォールバックする

### Changed

- Asset: アイコン・スプラッシュの原画をライト/ダーク 2 系統・計 4 点に刷新（#88）。アイコンは透過つきの円形になり、背景板なしで描画されるタスクバーでも輪郭が保たれる。タイル系ロゴはマニフェストの `BackgroundColor` 上に描画されテーマで変化しないため、従来どおりダーク原画のみから生成する
- Asset: `app.ico` を `scripts/Generate-MsixAssets.ps1` の生成対象に追加（#88）。従来はリポジトリに直接コミットされた生成物であり、原画を差し替えてもタイトルバー・Alt+Tab のアイコンだけが旧世代のまま取り残される状態だった

## [0.1.4] - 2026-07-26

起動時スプラッシュの表示と Windows パッケージアセット（Start メニュータイル・DPI 別アイコン）の整備、およびアセット生成まわりの不具合修正を含むパッチリリース。

### Added

- App: 起動時のスプラッシュ表示を追加（#81）。MSIX の `uap:SplashScreen` は UWP 専用要素であり WinUI 3 デスクトップアプリでは OS が描画しないため、WinUIEx の `SimpleSplashScreen` を `Application.Start` より前に呼び出す独自 `Program.Main`（`DISABLE_XAML_GENERATED_MAIN`）で表示し、`MainWindow` の初回 `Activated` で破棄する。これにより WinUI ランタイム初期化中（`SelfContained` のため重い）の無表示区間も覆われる
- Asset: Start メニュータイル用の `Square71x71Logo`（小タイル）/ `Square310x310Logo`（大タイル）を追加し、`uap:DefaultTile` に `ShortName` と `ShowNameOnTiles` を設定（#82）。従来は `Square150x150Logo` からの拡縮で代用されていた
- Asset: アセット原画を `assets-source/` に配置し、リポジトリ単体で `scripts/Generate-MsixAssets.ps1` を再実行できるようにした（#83）。従来は原画がリポジトリ外にあり再生成できなかった

### Changed

- Asset: `scale-400` 派生を削除し、生成スケールを 100 / 125 / 150 / 200 に変更（#83）。400% スケーリングは実運用でほぼ存在せず、サイドロード配布のため Store 要件も適用されない。パッケージ内アセットは約 4.9MB から 3.8MB に減少
- Asset: `scripts/Generate-MsixAssets.ps1` が生成前に既存 PNG を削除するよう変更（#80）。命名規則を変更しても旧世代のファイルが取り残されない。あわせて生成対象から漏れていた `targetsize-32`（Explorer / Alt+Tab の標準サイズ）を生成リストに追加した
- App: `Package.appxmanifest` の `Version` をリリースバージョンに合わせ `0.1.4.0` へ更新（#83）。CI はタグから置換するため配布物には影響しないが、ローカルビルド時の乖離を解消する
- Asset: `Generate-MsixAssets.ps1` をリポジトリルートから `scripts/` へ移動し、既定の入出力パスを `$PSScriptRoot` 基準に変更（#85）。他の PowerShell スクリプトと配置が揃い、実行時の作業ディレクトリに依存しなくなる。#84 で修正したパス解決の不整合（削除は PowerShell の位置基準・書き込みは .NET `CurrentDirectory` 基準）と同種の事故を構造的に防ぐ

### Fixed

- App: ウィンドウのタイトルバー・Alt+Tab アイコンが既定のシステムアイコンのままだった問題を修正（#79）。WinUI 3 は `<ApplicationIcon>` で exe に埋め込んだアイコンをウィンドウへ適用しないため `AppWindow.SetIcon` を明示的に呼び出す。あわせて `Assets` に `CopyToOutputDirectory` を指定し、unpackaged 実行でもパスが解決できるようにした
- Asset: 100% DPI 環境で意図しない古い画像が表示されていた問題を修正（#80）。現行の生成スクリプトが出力しない `*.scale-100.png` が旧世代のまま残存しており、Windows のリソース解決では非修飾版よりも修飾子つきが優先されるため、最も一般的な DPI 環境で古いアイコンが使われていた

## [0.1.3] - 2026-07-25

Windows パッケージアセットの各種解像度対応とビルドツールの更新を含むパッチリリース。

### Added

- App: パッケージアセットの scale (100%, 125%, 150%, 200%, 400%) / targetsize 派生アセットおよび `app.ico` (マルチサイズ) を追加・生成（#69）

### Changed

- App: `Package.appxmanifest` の `BackgroundColor` を原稿画像の背景色にあわせて `#2a1250` へ変更（#69）
- App: `TachoGraphStudio.App.csproj` に `<ApplicationIcon>Assets\app.ico</ApplicationIcon>` を追加
- Asset: `scripts/Generate-MsixAssets.ps1` で `Square150x150Logo` を `icon.png` から生成するよう調整（#69）
- Build: `Microsoft.Windows.SDK.BuildTools` を `10.0.28000.2526` へアップデート（#71）

### Fixed

- Build: Release ワークフローの MSIX ビルドが MakeAppx エラー `80080204`（`The manifest must specify at least one Resource element with a Language attribute.`）で失敗する問題を修正（#76, #77）。`AppxBundle` の既定値 `Auto` が上記の scale 派生アセットを検出して自動バンドル化し、生成される `ForBundle\AppxManifest.xml` が MakeAppx の検証に落ちていた。配布は `.appinstaller` によるアーキテクチャ別 MSIX 単体のためバンドルは不要であり、`<AppxBundle>Never</AppxBundle>` を明示する

## [0.1.2] - 2026-07-20

名簿の業者フィルターとテンプレートのバックアップ手段を追加し、v0.1.1 の実機確認で挙がった表示まわりのフィードバックを反映したパッチリリース。

### Added

- App/Core: 名簿サイドバーに業者フィルターを追加（#61）。Supabase の `vendors` / `vendor_ctrl_num_ranges`（`purpose='view'`、共通ゾーン＋自社範囲）を anon key で読み取り専用参照し、選択業者の ctrl_num 範囲で名簿を絞り込む。業者定義はアプリ側にハードコードせずテーブル参照とし、名簿と同様のオフラインキャッシュ（`CachedVendorClient` / `JsonVendorCache`）と `RosterFilterSettings.VendorCode` による選択の永続化を備える。取得失敗時は警告表示のうえ業者フィルターなしで続行する
- App/Core: テンプレートのバックアップ手段を追加（#60）。テンプレート編集画面に「フォルダへ一括エクスポート」を追加し、保存済みテンプレートを選択フォルダへ GIMP 互換 JSON のまま `{id}.json` として書き出す（同名は上書き、壊れたファイルはスキップして報告）。あわせて既存の「ファイルから追加」を複数ファイル選択に対応させ、バックアップからの一括復元を可能にした
- CI: テスト実行時にコードカバレッジ（Cobertura）を収集し Codecov へアップロードするステップと、カバレッジ低下を informational として扱う `codecov.yml` を追加

### Changed

- App: 名簿サイドバーのシーズンフィルターで「通年」を「通年のみ」へ変更し、冬期・夏期に通年が含まれることを示すツールチップを追加（#62）。通年は夏冬に追加される性質であり単独カテゴリではないことを表記で明確にした。絞り込みロジック（`RosterFilter.MatchesSeason`）は変更なし

### Fixed

- App: チャート紙様式 `ComboBox` の選択肢が `ToString()` フォールバックで冗長表示されていた問題を修正。`TemplateSelectionItemTemplateSelector` に 2 引数版 `SelectTemplateCore` を override し、テンプレート名のみを表示する。あわせて編集導線の文言を「テンプレート登録・編集」へ変更（#59）
- App: 印字日付が Windows の地域設定によって `2026-12-25` 等になる問題を修正。カスタム書式中の `/` はカルチャの日付区切り文字へ置換されるため、`InvariantCulture` で整形して常に `yyyy/MM/dd` を維持する。出力ファイル名・チャート文字入れは区切り文字を除去・分割して扱うため成果物への影響はなく、表示書式のみの差異だった

## [0.1.1] - 2026-07-19

ステージ UI を実運用に合わせて再編し、円盤ごとのテンプレート・手書き設定、テンプレートプレビュー、ズーム・パン追従、外周ドラッグ回転を改善したパッチリリース。

### Changed

- App: 円盤外周をマウス左ボタンでドラッグして回転補正できる操作を追加。pointer capture中の角度差を±180°へ正規化して0.5°単位で選択円盤に反映し、hover／ドラッグ中はカーソルと外周表示でフィードバックする。touch/penのズーム・パン、スライダー・数値入力・リセットは維持する（FR-07、UR-04、#54）
- App: サムネイルナビをプレビュー左側の垂直スクロール列へ、回転スライダー・数値入力・リセットを右側の縦レールへ移動し、プレビューの縦領域を拡大。既存の円盤選択・ステータス表示・角度同期は維持する（FR-04、FR-07、UR-03〜04、#53）
- App: シート取込、チャート紙様式の選択・編集導線、設定を右ペイン上部の1行へ集約。トップバーは処理対象日と手書きスキップ一括設定に整理し、テンプレート編集は様式 `ComboBox` 最下段の既存導線を維持する（#43、#52）
- App: プレビューの十字ガイドを画像と同じコンテンツ座標系へ移し、回転から独立したままズーム・パンへ追従するよう変更。拡大時は水平・垂直スクロールバーを自動表示する（FR-06、#46）
- App: 手書きスキップを円盤ごとに個別設定できるチェックボックスをメタデータ行へ追加し、トップバーは全円盤への一括適用と新規取込の既定値として維持。手書きスキップ時のファイル名を `YYYYMMDD_登録番号_運転者_手書き.png` へ変更し、運転者名を保持する（FR-17、#45）
- App: テンプレート編集プレビューの背景へ選択円盤の回転補正を反映し、フィールドラベルを選択円盤の印字日付・登録番号・運転者名等で表示するよう変更。値が空または未知フィールドの場合はフィールド名へフォールバックする（FR-18、FR-24、#44）
- App: チャート紙様式（テンプレート）の選択を円盤ごとに保持するよう変更（FR-16、実機動作確認による #43）。`DiscMetadata.SelectedTemplateId` を新設し、`StageViewModel.SelectedTemplate` は選択中円盤の切替に追従する。新規取込時は直近の選択を初期値として引き継ぐ。トップバーの様式 `ComboBox` は選択が主導線となり、「テンプレート編集」への遷移はドロップダウン最下段の専用エントリ（`TemplateEditEntry`）へ統合し、単独のボタンは廃止した

## [0.1.0] - 2026-07-19

Phase 1〜4（プロジェクト骨格・MSIX 配布・名簿連携・画像処理・文字入れ・テンプレート・保存フロー・設定永続化）を完了した最初の機能リリース。モックと同等のワークフロー（シート取込 → 円盤分割 → 背景除去 → 回転補正 → 名簿連携の文字入れ → 透過 PNG 保存 → 次の円盤へ）が end-to-end で動作する。

### Added

- 要件定義書・UI モックを `docs/` に配置
- アーキテクチャ文書（`docs/architecture.md`）
- README / LICENSE (MIT) / CHANGELOG
- .NET 10 / WinUI 3 ソリューションスケルトン（App / Core / Core.Tests、Windows App SDK 2.3.1）
- CI（GitHub Actions: dotnet format / build / test）
- Renovate 設定（`github>scottlz0310/renovate-config` プリセットを拡張）
- lefthook（pre-commit で `dotnet format --verify-no-changes`）
- MSIX + `.appinstaller` 配布パイプライン（タグ push で署名済み MSIX を GitHub Releases へ発行、self-contained でランタイム同梱）
- 署名証明書生成スクリプト（`scripts/New-SigningCertificate.ps1`）・インストールスクリプト（`scripts/Install-TachoGraphStudio.ps1`）
- Supabase `machine_picklist` の読み取り専用 PostgREST クライアントとオフライン名簿キャッシュ
- シーズン・キーワード・管理番号・`is_tacho_target` による名簿フィルタとフィルタ設定のローカル永続化
- `Core.Settings`: `ISecretStore` 抽象と `SupabaseCredentials`（URL・anon キーのバリデーション付きモデル）
- App: DPAPI（`ProtectedData`, `CurrentUser` スコープ）による `ISecretStore` 実装。暗号化済みペイロードのみを `ApplicationData.LocalCacheFolder` 配下に永続化し、平文の設定ファイルには書かない
- App: Supabase 接続設定 `ContentDialog`。初回起動時（未設定時）に自動表示し、設定ボタンから再入力・変更が可能
- App: 名簿サイドバー実装前の暫定導線として、キー未設定・無効時に `InfoBar` で設定を促す（名簿以外の機能は引き続き利用可能）
- `Core.Settings`: `SupabaseCredentialsValidator`。保存前に `machine_picklist` へ実接続し、フォーマットのみでは検出できない無効な anon キー（401/403 等）を弾く
- `Core.Settings`: `ISecretStore.TryWriteAsync` 拡張メソッド。DPAPI・ディスク書き込み失敗時に例外を伝播させず呼び出し元へ通知する
- App: 名簿サイドバー UI（`WinUI.TableView` によるグリッド、シーズン・タコ対象フィルタ、キーワード検索、管理番号ジャンプ）。行クリック選択・選択行ハイライトに対応(UR-01, UR-02)
- App: `RosterViewModel`（`CommunityToolkit.Mvvm`）。名簿の取得・フィルタ適用・選択状態・読み込み中/エラー/未接続の表示状態を管理し、シーズン・タコ対象フィルタの変更をローカル永続化と連動させる
- `Core.Imaging`: シート読込（FR-01, FR-02）。`SheetLoader` が JPEG / PDF（複数ページ）/ 複数ファイルのバッチ投入を `IAsyncEnumerable<SheetImage>` で逐次供給する。Core はエンコード済み画像バイト列のみを扱い、デコードは円盤分割（issue #8, OpenCvSharp）に委ねる
- App: `WindowsPdfRasterizer`。`Windows.Data.Pdf`（OS 標準）による `IPdfRasterizer` 実装。既定 600dpi でページをラスタライズする（NFR-03）
- `Core.Imaging`: 円盤の自動検出・分割（FR-03）。`SheetSplitter` が GIMP 版 `split_by_auto_detect` の実績値（threshold=15・padding=20px・円盤径 123.5mm・最小サイズ=径の 2/3・解析長辺 1200px）を移植し、しきい値・パディング・最大枚数・DPI を `DiscSplitOptions` で調整可能にする。OpenCvSharp4 はこの変更で導入
- `Core.Imaging`: 充填率フィルタ（`MinFillRatio`、既定 0.4）。スキャナ縁の黒帯がページを一周し bbox がシート全体になる誤検出（実スキャンで fill=0.013、実円盤は 0.77 前後）を除外する
- `Core.Imaging`: 背景除去（FR-05）。`BackgroundRemover` が前景輪郭への楕円フィット（`Cv2.FitEllipse`）で白地背景を除去し BGRA へアルファ化、楕円 bbox へクロップする。しきい値・楕円パディングは `BackgroundRemovalOptions` で調整可能。フィット楕円（`RotatedRect`）は回転補正の十字ガイド基準（FR-06）用に結果へ公開する
- App: ステージ UI 第 1 弾（FR-04）。「シート取込」ボタン（`FileOpenPicker`、PDF/JPEG 複数選択）から読込→分割→背景除去のパイプライン（`StagePipeline`）を通し、円盤をサムネイルナビ（No.1〜・未処理/処理済み/スキップ表示）へ逐次展開、選択円盤を透過プレビュー表示する。ズーム・十字ガイド・回転補正は第 2 弾で実装
- App: 名簿サイドバーの幅をスプリッタで可変化（#25）。サイドバーとステージの間に `GridSplitter`（CommunityToolkit.WinUI.Controls.Sizers — キーボード操作・AutomationPeer 対応）を配置し、幅 240〜720px の範囲で調整できる。永続化はウィンドウ状態と合わせて #15 で対応
- App: ステージ UI 第 2 弾（FR-06〜08）。`DiscPreviewControl` に画像と独立した十字ガイド、`RotateTransform` による非破壊のリアルタイム回転、ビューポート中心を保つズームイン/アウトを実装。回転補正はスライダー（-180°〜+180°）・数値入力・リセットで操作し、角度は円盤ごとに保持。全画面拡大はウィンドウ全面のオーバーレイで同一プレビューを表示する

- `Core.Templates`: チャート紙様式テンプレート（FR-16, FR-25）。GIMP 版 JSON フォーマットの**継承を決定**（#11・要件定義書 未決事項 #2）し、互換モデル（`ChartTemplate`、snake_case・欠落キーは旧実装と同じ既定値）・検証付きシリアライザ（round-trip）・文字入れ座標計算（`CalculatePlacement`: 位置=画像サイズ比、フォントサイズ=短辺比）を実装。実運用テンプレート（Task-Meter / Yazaki45）を fixture に互換性を回帰テストで固定。インポーター（FR-26）は不要と判断
- `Core.Templates`: テンプレートの永続化（FR-24 第 1 弾）。`FileTemplateStore` が 1 テンプレート = 1 JSON ファイル（GIMP 互換フォーマット）をディレクトリで管理する。原子的書き込み（一時ファイル + Move）、一部ファイル破損時も残りを利用できる読込結果（`TemplateStoreListResult`）、テンプレート名からのファイル名生成（サニタイズ・重複回避）
- App: `TemplateEditorViewModel`（FR-24 第 1 弾）。テンプレートの一覧・新規作成（旧 GIMP 版標準フィールドキーをシード）・複製・削除・保存（dirty 管理・フィールド名重複検証）・旧テンプレート JSON の取り込み、フィールドの追加/削除/編集（位置・フォント・色・整列・表示/必須。NumberBox の NaN・範囲外値は状態境界でサニタイズ）を管理する。編集 UI（全画面オーバーレイ・ドラッグ位置調整）は第 2 弾で実装
- App: テンプレート編集 UI（FR-24 第 2 弾）。トップバーの「テンプレート」ボタンから開く全画面オーバーレイ `TemplateEditorOverlay`。テンプレート一覧（新規・複製・削除・未保存マーカー）、プレビューキャンバス（フィールドラベルを比率座標に描画し**ドラッグで位置調整**。背景はステージ選択中の円盤またはプレースホルダー円、参考サイズのアスペクト比でフィット）、フィールドプロパティパネル（位置・フォント・サイズ比・色・太字/斜体・水平/垂直基準・表示/必須）、旧 GIMP 版テンプレート JSON のインポート（`FileOpenPicker`）、未保存変更の破棄確認・削除確認ダイアログを実装
- `Core.Templates`: `ChartTextComposer`（FR-16, FR-18）。テンプレートのフィールド名（date_year/date_month/date_day/vehicle_no/driver/vehicle_type）と入力値（`ChartTextValues`）の対応付け + 配置計算。日付は「2026/12/25」形式の文字列を区切り文字で分解し、和暦等の非数値表記も通す。プレビューの文字レイヤー（#13）と確定保存の本合成（#14）が共有する
- App: 文字入れメタデータ（FR-13〜15, FR-17 第 1 弾）。`DiscMetadata`（印字日付・登録番号・運転者名・車種・手書きスキップ）を円盤ごとに保持し、名簿の行選択で選択中円盤へ自動反映（FR-13）、処理対象日 `TargetDate` の変更で全円盤の印字日付へ一括同期（FR-14）、個別の手修正は次の一括指定まで保持（FR-15）。`StageViewModel` にチャート紙様式の選択（`FileTemplateStore` から読込、FR-16）を追加。トップバー・メタデータエディタ・プレビュー文字レイヤーの UI は第 2 弾で実装
- App: 文字入れ・メタデータエディタ UI（FR-13〜18 第 2 弾）。トップバーに処理対象日（`CalendarDatePicker`、印字日付へ一括同期）・チャート紙様式 `ComboBox`・手書きスキップを配置し、回転補正の下に印字日付・登録番号・運転者名の手修正エディタ行を追加。`DiscPreviewControl` に文字入れレイヤー（`ChartTextComposer` による配置計算。画像の回転と独立し、ズーム・スクロールに追従。表示中の画像実寸に合わせてレターボックスを除外）を実装し、メタデータ変更をリアルタイム反映。手書きスキップ時は文字レイヤーを非表示にする
- `Core.Naming`: 出力ファイル名の生成（FR-17, FR-20 第 1 弾）。`OutputNaming.CreateFileName` が `YYYYMMDD_登録番号_運転者.png`（手書きスキップ時は運転者部を「手書き」）を生成。印字日付（手修正可能な文字列）は区切り文字を除いて日付部にし、ファイル名に使えない文字はサニタイズする
- `Core.Imaging`: 本合成（FR-19 第 1 弾）。`DiscComposer.ComposePng` が回転補正（プレビューと同じ時計回り、premultiplied 補間）と文字入れ（`ChartTextComposer` の配置、回転と独立）をフル解像度で合成しアルファ付き PNG を生成する。文字描画は SkiaSharp を新規導入（OpenCV の `putText` は日本語非対応のため。§1.3 の代替検討条項に基づく）。指定フォントに無いグリフはフォールバックし日本語を正しく描画する
- `Core.Imaging`: `PremultipliedAlpha`。本合成の入力を無劣化に保つため `ProcessedDisc` のフル解像度をストレートアルファ BGRA に変更し、表示用の premultiplied 変換を利用側で行うようにした（サムネイルは縮小補間の色にじみを避けるため premultiplied のまま）。保存フロー UI（ファイル名プレビュー・確定保存して次へ）は第 2 弾で実装
- App: 保存・逐次処理フロー（FR-19〜21 第 2 弾）。ステージ下部の保存アクションバーに、メタデータ編集へリアルタイム追従するファイル名プレビュー（`保存先: <出力先>\YYYYMMDD_登録番号_運転者.png`）、出力先の `FolderPicker` 選択（永続化は #15）、「確定保存して次へ」を実装。保存は `DiscComposer` の本合成をバックグラウンドで実行して透過 PNG を書き出し、円盤を処理済みにして次の未処理円盤へ自動遷移する（後続が無ければ先頭側の未処理へ、未処理が無ければ現在位置に留まる）。これで Phase 4 完了条件（モックと同等のワークフローが end-to-end で動作）を満たす
- `Core.Settings`: アプリ状態の永続化（FR-22）。`AppState`（出力先・前回の処理対象日・テンプレート選択 ID・サイドバー幅・ウィンドウ配置）と `JsonAppStateStore`（`AtomicJsonFile`、バージョン付き JSON）
- App: アプリ状態の起動時復元と自動保存（FR-22）。起動時に出力先（存在確認付き）・処理対象日・様式選択・サイドバー幅・ウィンドウ位置/サイズ/最大化を復元（モニタ構成変更に備え最寄りディスプレイの作業領域へ収める）。変更はデバウンス（500ms）で自動保存し、終了時に最終保存する。読込失敗時は既定値で起動（名簿フィルタは既存の `JsonRosterFilterSettingsStore` が担当）

### Changed

- `.appinstaller` の配置先を GitHub Releases に決定（要件定義書 §1.3・アーキテクチャ §5 に反映）
- インストールスクリプトに UAC 自己昇格を追加（非管理者ターミナルからの実行に対応）
- `AtomicJsonFile<TDocument>` を `Core.Roster` から `Core.Persistence` へ移動し public 化（App 側の `ISecretStore` 実装からも再利用するため）
- App: Supabase 未設定・無効時の導線をトップレベル `InfoBar` から名簿サイドバー内の表示に統合(アーキテクチャ §3.3 の方針どおり、名簿パネル実装後は同パネル内の導線に一本化)

[Unreleased]: https://github.com/scottlz0310/tacho-graph-studio/compare/v0.4.0...HEAD
[0.4.0]: https://github.com/scottlz0310/tacho-graph-studio/compare/v0.3.1...v0.4.0
