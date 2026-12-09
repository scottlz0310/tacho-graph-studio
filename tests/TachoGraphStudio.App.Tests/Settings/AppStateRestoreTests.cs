using TachoGraphStudio.App.Settings;

namespace TachoGraphStudio.App.Tests.Settings;

// 保存済みサイドバー幅の復元判定(#137)。状態ファイルは手動編集や旧バージョンの書き込みで壊れうる
public sealed class AppStateRestoreTests
{
    private const double MinWidth = 240.0;
    private const double MaxWidth = 640.0;

    [Fact]
    public void ResolveSidebarWidth_WithoutSavedWidthReturnsNull()
    {
        Assert.Null(AppStateRestore.ResolveSidebarWidth(null, MinWidth, MaxWidth));
    }

    // 非有限値をそのまま列幅へ入れるとレイアウトが壊れる
    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void ResolveSidebarWidth_WithNonFiniteWidthReturnsNull(double savedWidth)
    {
        Assert.Null(AppStateRestore.ResolveSidebarWidth(savedWidth, MinWidth, MaxWidth));
    }

    [Theory]
    [InlineData(240.0, 240.0)]
    [InlineData(360.0, 360.0)]
    [InlineData(640.0, 640.0)]
    public void ResolveSidebarWidth_WithinRangeKeepsSavedWidth(double savedWidth, double expected)
    {
        Assert.Equal(expected, AppStateRestore.ResolveSidebarWidth(savedWidth, MinWidth, MaxWidth));
    }

    // 列の下限・上限が変わった場合や、負値・極端な値が保存されていた場合に収める
    [Theory]
    [InlineData(0.0, MinWidth)]
    [InlineData(-100.0, MinWidth)]
    [InlineData(239.9, MinWidth)]
    [InlineData(640.1, MaxWidth)]
    [InlineData(100000.0, MaxWidth)]
    public void ResolveSidebarWidth_OutsideRangeIsClamped(double savedWidth, double expected)
    {
        Assert.Equal(expected, AppStateRestore.ResolveSidebarWidth(savedWidth, MinWidth, MaxWidth));
    }

    private static readonly PaneWidthConstraint SidebarSpec = new(420, 240, 720);
    private static readonly PaneWidthConstraint ThumbnailSpec = new(140, 108, 260);
    private static readonly PaneWidthConstraint RotationSpec = new(116, 96, 200);
    private static readonly PaneWidthConstraint MetadataSpec = new(280, 220, 440);
    private const double ReservedWidth = 360.0; // 余白 32 + スプリッタ 48 + プレビュー最小幅 280

    [Fact]
    public void ResolvePaneWidths_UsesDefaultsWhenUnsetAndFitsWideWindow()
    {
        ResolvedPaneWidths resolved = AppStateRestore.ResolvePaneWidths(
            null,
            null,
            null,
            null,
            SidebarSpec,
            ThumbnailSpec,
            RotationSpec,
            MetadataSpec,
            availableWidth: 1920,
            reservedWidth: ReservedWidth);

        Assert.Equal(new ResolvedPaneWidths(420, 140, 116, 280), resolved);
    }

    [Fact]
    public void ResolvePaneWidths_KeepsSavedWidthsWithinBudget()
    {
        ResolvedPaneWidths resolved = AppStateRestore.ResolvePaneWidths(
            500,
            160,
            130,
            320,
            SidebarSpec,
            ThumbnailSpec,
            RotationSpec,
            MetadataSpec,
            availableWidth: 1920,
            reservedWidth: ReservedWidth);

        Assert.Equal(new ResolvedPaneWidths(500, 160, 130, 320), resolved);
    }

    // 広い画面で保存した幅を狭い画面で復元しても中央プレビューの最小幅を割らないよう按分縮小する(#196)
    [Fact]
    public void ResolvePaneWidths_ProportionallyShrinksSlackWhenExceedingAvailableWidth()
    {
        // 保存合計 = 640 + 208 + 146 + 320 = 1314 (余裕合計 = 400 + 100 + 50 + 100 = 650)
        // 予算 = 1349 - 360 = 989 → 超過 325 (余裕合計のちょうど 50%)
        ResolvedPaneWidths resolved = AppStateRestore.ResolvePaneWidths(
            640,
            208,
            146,
            320,
            SidebarSpec,
            ThumbnailSpec,
            RotationSpec,
            MetadataSpec,
            availableWidth: 1349,
            reservedWidth: ReservedWidth);

        Assert.Equal(440, resolved.Sidebar, precision: 6);
        Assert.Equal(158, resolved.Thumbnail, precision: 6);
        Assert.Equal(121, resolved.Rotation, precision: 6);
        Assert.Equal(270, resolved.Metadata, precision: 6);
    }

    // 極端に狭いウィンドウでは各ペインを最小幅へフォールバックする
    [Theory]
    [InlineData(800.0)]
    [InlineData(500.0)]
    public void ResolvePaneWidths_FallsBackToMinimumsWhenWindowTooNarrow(double availableWidth)
    {
        ResolvedPaneWidths resolved = AppStateRestore.ResolvePaneWidths(
            600,
            220,
            180,
            400,
            SidebarSpec,
            ThumbnailSpec,
            RotationSpec,
            MetadataSpec,
            availableWidth: availableWidth,
            reservedWidth: ReservedWidth);

        Assert.Equal(new ResolvedPaneWidths(240, 108, 96, 220), resolved);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(0.0)]
    [InlineData(-100.0)]
    [InlineData(double.NaN)]
    public void ResolvePaneWidths_WithoutValidAvailableWidthSkipsBudgetShrink(double? availableWidth)
    {
        ResolvedPaneWidths resolved = AppStateRestore.ResolvePaneWidths(
            700,
            250,
            190,
            420,
            SidebarSpec,
            ThumbnailSpec,
            RotationSpec,
            MetadataSpec,
            availableWidth: availableWidth,
            reservedWidth: ReservedWidth);

        Assert.Equal(new ResolvedPaneWidths(700, 250, 190, 420), resolved);
    }
}
