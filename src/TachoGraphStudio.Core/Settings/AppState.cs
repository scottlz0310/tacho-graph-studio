namespace TachoGraphStudio.Core.Settings;

// アプリ状態の永続化モデル(FR-22)。null は「未保存(既定値のまま)」を表し、
// 復元側は各項目を個別に既定へフォールバックできる
public sealed record AppState
{
    public string? OutputDirectory { get; init; }

    // 前回の処理対象日。翌日以降の起動では当日を使うかどうかの判断は復元側が行う
    public DateOnly? LastTargetDate { get; init; }

    // 選択していたチャート紙様式のテンプレート ID(ITemplateStore の ID)
    public string? SelectedTemplateId { get; init; }

    // PNG 書き出し DPI。null は現行の既定値(600dpi)を表す
    public int? ExportDpi { get; init; }

    // null は従来の画像処理既定値を表す。旧 app-state.json との後方互換を維持する
    public ImageProcessingSettings? ImageProcessing { get; init; }

    // 更新後の変更点を最後に表示したパッケージバージョン。null は未記録を表す。
    // 既存状態ファイルでの未記録と新規インストールの区別は表示側が行う
    public string? LastShownVersion { get; init; }

    public double? SidebarWidth { get; init; }

    public double? ThumbnailPaneWidth { get; init; }

    public double? RotationPaneWidth { get; init; }

    public double? MetadataPaneWidth { get; init; }

    public RosterColumnWidths? RosterColumnWidths { get; init; }

    public WindowPlacement? Window { get; init; }
}

// 名簿テーブル各列の幅(論理ピクセル、#198)。null は既定幅(*追従など)を表す
public sealed record RosterColumnWidths
{
    public double? ControlNumber { get; init; }

    public double? Detail { get; init; }

    public double? VehicleType { get; init; }

    public double? RegistrationNumber { get; init; }

    public double? Driver { get; init; }
}

// 通常表示時のウィンドウ位置・サイズ(物理ピクセル)と最大化状態
public sealed record WindowPlacement(int X, int Y, int Width, int Height, bool IsMaximized);
