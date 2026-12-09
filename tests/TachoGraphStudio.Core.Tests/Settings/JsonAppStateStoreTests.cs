using TachoGraphStudio.Core.Settings;

namespace TachoGraphStudio.Core.Tests.Settings;

public sealed class JsonAppStateStoreTests : IDisposable
{
    private readonly string _temporaryDirectory = Path.Combine(
        Path.GetTempPath(),
        $"TachoGraphStudio.Tests-{Guid.NewGuid():N}");

    private string StatePath => Path.Combine(_temporaryDirectory, "app-state.json");

    [Fact]
    public async Task WriteAndReadAsync_RoundTripsAllFields()
    {
        using JsonAppStateStore store = new(StatePath);
        AppState state = new()
        {
            OutputDirectory = @"C:\TestData\Pictures\タコチャート",
            LastTargetDate = new DateOnly(2026, 7, 19),
            SelectedTemplateId = "Yazaki45",
            ExportDpi = 300,
            ImageProcessing = new ImageProcessingSettings
            {
                Threshold = 12,
                PaddingPx = 32,
                EllipsePaddingPx = -4,
            },
            LastShownVersion = "0.1.6",
            SidebarWidth = 420.5,
            ThumbnailPaneWidth = 148.0,
            RotationPaneWidth = 120.5,
            MetadataPaneWidth = 300.0,
            RosterColumnWidths = new RosterColumnWidths
            {
                ControlNumber = 60.0,
                Detail = 110.5,
                VehicleType = 120.0,
                RegistrationNumber = 72.0,
                Driver = 90.0,
            },
            Window = new WindowPlacement(100, 50, 1440, 900, IsMaximized: false),
        };

        await store.WriteAsync(state);
        AppState? restored = await store.ReadAsync();

        Assert.Equal(state, restored);
    }

    [Fact]
    public async Task WriteAndReadAsync_RoundTripsEmptyState()
    {
        using JsonAppStateStore store = new(StatePath);
        AppState state = new();

        await store.WriteAsync(state);
        AppState? restored = await store.ReadAsync();

        Assert.Equal(state, restored);
        Assert.Null(restored!.OutputDirectory);
        Assert.Null(restored.LastTargetDate);
        Assert.Null(restored.SelectedTemplateId);
        Assert.Null(restored.ExportDpi);
        Assert.Null(restored.ImageProcessing);
        Assert.Null(restored.LastShownVersion);
        Assert.Null(restored.SidebarWidth);
        Assert.Null(restored.ThumbnailPaneWidth);
        Assert.Null(restored.RotationPaneWidth);
        Assert.Null(restored.MetadataPaneWidth);
        Assert.Null(restored.RosterColumnWidths);
        Assert.Null(restored.Window);
    }

    // 旧 app-state.json(追加 3 ペイン幅が未記録)をそのまま読み込めること(#196)
    [Fact]
    public async Task ReadAsync_LegacyFileWithoutNewPaneWidthsDefaultsThemToNull()
    {
        Directory.CreateDirectory(_temporaryDirectory);
        await File.WriteAllTextAsync(StatePath, """{"version":1,"sidebarWidth":380}""");
        using JsonAppStateStore store = new(StatePath);

        AppState? restored = await store.ReadAsync();

        Assert.NotNull(restored);
        Assert.Equal(380, restored.SidebarWidth);
        Assert.Null(restored.ThumbnailPaneWidth);
        Assert.Null(restored.RotationPaneWidth);
        Assert.Null(restored.MetadataPaneWidth);
        Assert.Null(restored.RosterColumnWidths);
    }

    [Fact]
    public async Task ReadAsync_MissingFileReturnsNull()
    {
        using JsonAppStateStore store = new(StatePath);

        Assert.Null(await store.ReadAsync());
    }

    [Theory]
    [InlineData("""{"version":999}""")]
    [InlineData("""{"version":0}""")]
    public async Task ReadAsync_UnsupportedVersionThrows(string document)
    {
        Directory.CreateDirectory(_temporaryDirectory);
        await File.WriteAllTextAsync(StatePath, document);
        using JsonAppStateStore store = new(StatePath);

        await Assert.ThrowsAsync<InvalidDataException>(() => store.ReadAsync());
    }

    [Fact]
    public async Task ReadAsync_CorruptedJsonThrows()
    {
        Directory.CreateDirectory(_temporaryDirectory);
        await File.WriteAllTextAsync(StatePath, "{ not json");
        using JsonAppStateStore store = new(StatePath);

        await Assert.ThrowsAnyAsync<Exception>(() => store.ReadAsync());
    }

    [Fact]
    public async Task WriteAsync_OverwritesPreviousState()
    {
        using JsonAppStateStore store = new(StatePath);
        await store.WriteAsync(new AppState { SelectedTemplateId = "Yazaki45" });

        await store.WriteAsync(new AppState { SelectedTemplateId = "Task-Meter" });
        AppState? restored = await store.ReadAsync();

        Assert.Equal("Task-Meter", restored!.SelectedTemplateId);
    }

    public void Dispose()
    {
        if (Directory.Exists(_temporaryDirectory))
        {
            Directory.Delete(_temporaryDirectory, recursive: true);
        }
    }
}
