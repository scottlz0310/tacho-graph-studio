namespace TachoGraphStudio.App.Settings;

public readonly record struct PaneWidthConstraint(double DefaultWidth, double MinWidth, double MaxWidth);

public readonly record struct ResolvedPaneWidths(
    double Sidebar,
    double Thumbnail,
    double Rotation,
    double Metadata);

// アプリ状態(FR-22)の復元のうち、ViewModel が持たない画面レイアウト値の判定(#137, #196)。
// 状態ファイルは手動編集や旧バージョンの書き込みで壊れうるため、
// そのまま適用せず利用できる値かどうかをここで判定する
public static class AppStateRestore
{
    /// <summary>
    /// 保存されたペイン幅を、実際に適用してよい値へ解決する。
    /// 未保存・非有限値(壊れた状態ファイル)なら null を返し、既定幅のままにする。
    /// </summary>
    /// <param name="savedWidth">保存されていた幅。未保存なら null。</param>
    /// <param name="minWidth">列に設定された下限。</param>
    /// <param name="maxWidth">列に設定された上限。</param>
    public static double? ResolveSidebarWidth(double? savedWidth, double minWidth, double maxWidth)
    {
        if (savedWidth is not { } width || !double.IsFinite(width))
        {
            return null;
        }

        return Math.Clamp(width, minWidth, maxWidth);
    }

    /// <summary>
    /// 5 ペイン構成の固定 4 ペイン幅を復元する(#196)。
    /// 個別の上下限クランプに加え、現在の利用可能幅に対して中央プレビューの最小幅と
    /// スプリッタ・余白を確保できるよう、超過分を各ペインの余裕分(MinWidth 超過分)で按分縮小する。
    /// </summary>
    public static ResolvedPaneWidths ResolvePaneWidths(
        double? savedSidebarWidth,
        double? savedThumbnailWidth,
        double? savedRotationWidth,
        double? savedMetadataWidth,
        PaneWidthConstraint sidebarConstraint,
        PaneWidthConstraint thumbnailConstraint,
        PaneWidthConstraint rotationConstraint,
        PaneWidthConstraint metadataConstraint,
        double? availableWidth,
        double reservedWidth)
    {
        double sidebar = ResolveOrDefault(savedSidebarWidth, sidebarConstraint);
        double thumbnail = ResolveOrDefault(savedThumbnailWidth, thumbnailConstraint);
        double rotation = ResolveOrDefault(savedRotationWidth, rotationConstraint);
        double metadata = ResolveOrDefault(savedMetadataWidth, metadataConstraint);

        if (availableWidth is not { } totalAvailable
            || !double.IsFinite(totalAvailable)
            || totalAvailable <= 0)
        {
            return new ResolvedPaneWidths(sidebar, thumbnail, rotation, metadata);
        }

        double safeReserved = double.IsFinite(reservedWidth) && reservedWidth > 0 ? reservedWidth : 0;
        double maxFixedBudget = totalAvailable - safeReserved;
        double fixedSum = sidebar + thumbnail + rotation + metadata;

        if (fixedSum <= maxFixedBudget)
        {
            return new ResolvedPaneWidths(sidebar, thumbnail, rotation, metadata);
        }

        double sidebarSlack = Math.Max(0, sidebar - sidebarConstraint.MinWidth);
        double thumbnailSlack = Math.Max(0, thumbnail - thumbnailConstraint.MinWidth);
        double rotationSlack = Math.Max(0, rotation - rotationConstraint.MinWidth);
        double metadataSlack = Math.Max(0, metadata - metadataConstraint.MinWidth);
        double totalSlack = sidebarSlack + thumbnailSlack + rotationSlack + metadataSlack;
        double excess = fixedSum - maxFixedBudget;

        if (totalSlack <= 0 || excess >= totalSlack)
        {
            return new ResolvedPaneWidths(
                sidebarConstraint.MinWidth,
                thumbnailConstraint.MinWidth,
                rotationConstraint.MinWidth,
                metadataConstraint.MinWidth);
        }

        double shrinkRatio = excess / totalSlack;
        return new ResolvedPaneWidths(
            Math.Max(sidebarConstraint.MinWidth, sidebar - (sidebarSlack * shrinkRatio)),
            Math.Max(thumbnailConstraint.MinWidth, thumbnail - (thumbnailSlack * shrinkRatio)),
            Math.Max(rotationConstraint.MinWidth, rotation - (rotationSlack * shrinkRatio)),
            Math.Max(metadataConstraint.MinWidth, metadata - (metadataSlack * shrinkRatio)));
    }

    private static double ResolveOrDefault(double? savedWidth, PaneWidthConstraint constraint) =>
        ResolveSidebarWidth(savedWidth, constraint.MinWidth, constraint.MaxWidth)
        ?? Math.Clamp(constraint.DefaultWidth, constraint.MinWidth, constraint.MaxWidth);
}
