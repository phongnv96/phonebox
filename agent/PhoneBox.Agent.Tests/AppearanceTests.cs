using System.Text.Json;
using PhoneBox.Agent;
using Xunit;

public sealed class AppearanceTests
{
    private static void WithConfig(string json, Action<ConfigStore> check)
    {
        var path = Path.Combine(Path.GetTempPath(), "phonebox-appearance-" + Guid.NewGuid().ToString("N") + ".json");
        File.WriteAllText(path, json);
        try { check(new ConfigStore(path)); }
        finally { File.Delete(path); }
    }

    [Fact]
    public void ExistingLayoutsDoNotAcquireAppearanceOverrides() => WithConfig("{}", store =>
    {
        var config = store.Get();
        Assert.Null(config.Display.Appearance);
        Assert.All(config.Pages, p => { Assert.Null(p.Appearance); Assert.All(p.Widgets!, w => Assert.Null(w.Appearance)); });
    });

    [Fact]
    public void ImportedAppearanceValuesAreBoundedAndOnlyKnownStylesAreAccepted() => WithConfig("""
        {"display":{"appearance":{"style":"url(private)","font":"url(evil)","fontScale":999,"radius":999,"gap":-5,"padding":99,"pagePadding":99}},
         "pages":[{"id":"p","title":"P","appearance":{"style":"flat","font":"serif","fontScale":10,"border":false},"widgets":[
          {"type":"note","w":6,"h":6,"appearance":{"font":"mono","fontScale":135,"radius":-5,"gap":99,"pagePadding":99,"shadow":false}}]}]}
        """, store =>
    {
        var config = store.Get();
        var global = config.Display.Appearance!;
        Assert.Null(global.Style); Assert.Null(global.Font); Assert.Equal(200, global.FontScale);
        Assert.Equal(32, global.Radius); Assert.Equal(0, global.Gap);
        Assert.Equal(24, global.Padding); Assert.Equal(32, global.PagePadding);
        var page = config.Pages.Single(); Assert.Equal("flat", page.Appearance!.Style); Assert.Equal("serif", page.Appearance.Font); Assert.Equal(50, page.Appearance.FontScale); Assert.False(page.Appearance.Border);
        var widget = page.Widgets!.Single(); Assert.Equal("mono", widget.Appearance!.Font); Assert.Equal(135, widget.Appearance.FontScale); Assert.Equal(0, widget.Appearance.Radius);
        Assert.Null(widget.Appearance.Gap); Assert.Null(widget.Appearance.PagePadding); Assert.False(widget.Appearance.Shadow);
        var publicJson = JsonSerializer.SerializeToElement(config.ToPublic(), new JsonSerializerOptions(JsonSerializerDefaults.Web));
        Assert.Equal("flat", publicJson.GetProperty("pages")[0].GetProperty("appearance").GetProperty("style").GetString());
        Assert.Equal("mono", publicJson.GetProperty("pages")[0].GetProperty("widgets")[0].GetProperty("appearance").GetProperty("font").GetString());
        Assert.Equal(135, publicJson.GetProperty("pages")[0].GetProperty("widgets")[0].GetProperty("appearance").GetProperty("fontScale").GetInt32());
        Assert.Equal(0, publicJson.GetProperty("pages")[0].GetProperty("widgets")[0].GetProperty("appearance").GetProperty("radius").GetInt32());
    });

    [Fact]
    public void DuplicatedWidgetsHaveIndependentAppearance()
    {
        var original = new WidgetConfig { Type = "note", Appearance = new() { Style = "flat", Font = "mono", FontScale = 125, Radius = 24 } };
        var clone = original.Clone();
        clone.Appearance!.Radius = 0;
        clone.Appearance.Font = "serif";
        clone.Appearance.FontScale = 90;
        Assert.Equal(24, original.Appearance.Radius);
        Assert.Equal("mono", original.Appearance.Font);
        Assert.Equal(125, original.Appearance.FontScale);
    }

    [Fact]
    public void InvalidAppearanceTypesDoNotOverwriteSettings() => WithConfig("{}", store =>
    {
        Assert.StartsWith("Invalid JSON:", store.Save("""{"display":{"appearance":{"radius":"invalid"}}}"""));
        Assert.StartsWith("Invalid JSON:", store.Save("""{"display":{"appearance":{"fontScale":"huge"}}}"""));
        Assert.Equal("{}", File.ReadAllText(store.Path));
    });

    [Fact]
    public void OnlyBuiltInWallpapersAreKeptAndNeverOnWidgets() => WithConfig("""
        {"display":{"appearance":{"wallpaper":"url(https://example.com/x.png)"}},
         "pages":[{"id":"p","title":"P","appearance":{"wallpaper":"aurora"},"widgets":[{"type":"note","w":6,"h":6,"appearance":{"wallpaper":"nord"}}]}]}
        """, store =>
    {
        var config = store.Get();
        Assert.Null(config.Display.Appearance!.Wallpaper);
        Assert.Equal("aurora", config.Pages.Single().Appearance!.Wallpaper);
        Assert.Null(config.Pages.Single().Widgets!.Single().Appearance!.Wallpaper);
    });

    [Fact]
    public void AgentAcceptsEveryWallpaperThePanelOffers()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, "android", "app", "src", "main", "assets", "www", "appearance.js"))) dir = dir.Parent;
        Assert.NotNull(dir);
        var js = File.ReadAllText(Path.Combine(dir!.FullName, "android", "app", "src", "main", "assets", "www", "appearance.js"));
        var block = js[js.IndexOf("const wallpapers", StringComparison.Ordinal)..js.IndexOf("const DRIFT_SECONDS", StringComparison.Ordinal)];
        var ids = System.Text.RegularExpressions.Regex.Matches(block, @"^\s{4}(\w+): \{", System.Text.RegularExpressions.RegexOptions.Multiline).Select(m => m.Groups[1].Value);
        Assert.Equal(AppearanceConfig.Wallpapers, ids);
    }

    [Theory]
    [InlineData("file:2b.mp4", true)]
    [InlineData("file:My photo (1).JPG", true)]
    [InlineData("file:../secret.png", false)]
    [InlineData("file:..\\secret.png", false)]
    [InlineData("file:C:\\x.png", false)]
    [InlineData("file:.hidden.png", false)]
    [InlineData("file:notes.txt", false)]
    [InlineData("file:", false)]
    [InlineData("https://example.com/x.png", false)]
    public void OnlyPlainWallpaperFileNamesAreIds(string id, bool ok) => Assert.Equal(ok, WallpaperFiles.IsId(id));

    [Fact]
    public void WallpaperFilesAreServedOnlyFromTheirFolderAndNotWhenTooBig()
    {
        var folder = Path.Combine(Path.GetTempPath(), "phonebox-wallpapers-" + Guid.NewGuid().ToString("N"));
        var before = WallpaperFiles.Folder;
        Directory.CreateDirectory(folder);
        WallpaperFiles.Folder = folder;
        try
        {
            File.WriteAllBytes(Path.Combine(folder, "a.png"), [1, 2, 3]);
            File.WriteAllBytes(Path.Combine(folder, "b.txt"), [1]);
            File.WriteAllBytes(Path.Combine(Path.GetDirectoryName(folder)!, "outside.png"), [1]);
            using (var big = File.Create(Path.Combine(folder, "big.mp4"))) big.SetLength(WallpaperFiles.MaxBytes + 1);
            Assert.Equal(["a.png"], WallpaperFiles.List());
            Assert.NotNull(WallpaperFiles.Find("a.png"));
            Assert.Null(WallpaperFiles.Find("big.mp4"));
            Assert.Null(WallpaperFiles.Find("../outside.png"));
            Assert.Null(WallpaperFiles.Find("missing.png"));
        }
        finally { WallpaperFiles.Folder = before; Directory.Delete(folder, true); File.Delete(Path.Combine(Path.GetTempPath(), "outside.png")); }
    }

    [Fact]
    public void FileWallpapersSurviveNormalizeOnPagesButNotOnWidgets() => WithConfig("""
        {"display":{"appearance":{"wallpaper":"file:2b.mp4"}},
         "pages":[{"id":"p","title":"P","appearance":{"wallpaper":"file:../x.png"},"widgets":[{"type":"note","w":6,"h":6,"appearance":{"wallpaper":"file:a.png"}}]}]}
        """, store =>
    {
        var config = store.Get();
        Assert.Equal("file:2b.mp4", config.Display.Appearance!.Wallpaper);
        Assert.Null(config.Pages.Single().Appearance!.Wallpaper);
        Assert.Null(config.Pages.Single().Widgets!.Single().Appearance!.Wallpaper);
    });

    [Fact]
    public void WallpaperFramingIsClampedAndNeverOnWidgets() => WithConfig("""
        {"display":{"appearance":{"wallpaper":"file:a.png","wallpaperX":150,"wallpaperY":-5,"wallpaperZoom":20}},
         "pages":[{"id":"p","title":"P","appearance":{"wallpaperZoom":900},"widgets":[{"type":"note","w":6,"h":6,"appearance":{"wallpaperX":10,"wallpaperZoom":150}}]}]}
        """, store =>
    {
        var config = store.Get();
        var global = config.Display.Appearance!;
        Assert.Equal((100, 0, 100), (global.WallpaperX, global.WallpaperY, global.WallpaperZoom));
        Assert.Equal(300, config.Pages.Single().Appearance!.WallpaperZoom);
        var widget = config.Pages.Single().Widgets!.Single().Appearance!;
        Assert.Null(widget.WallpaperX);
        Assert.Null(widget.WallpaperZoom);
    });

    [Fact]
    public async Task AnUploadedWallpaperReplacesOneOfTheSameNameAndStopsAtTheSizeLimit()
    {
        var folder = Path.Combine(Path.GetTempPath(), "phonebox-wallpaper-upload-" + Guid.NewGuid().ToString("N"));
        var before = WallpaperFiles.Folder;
        WallpaperFiles.Folder = folder;
        try
        {
            Assert.Equal("a.png", await WallpaperFiles.SaveAsync("a.png", new MemoryStream([1, 2]), default));
            Assert.Equal("a.png", await WallpaperFiles.SaveAsync("a.png", new MemoryStream([3]), default));
            Assert.Equal([3], await File.ReadAllBytesAsync(Path.Combine(folder, "a.png")));
            Assert.Equal(["a.png"], WallpaperFiles.List());
            Assert.Null(await WallpaperFiles.SaveAsync("big.mp4", new ZeroStream(WallpaperFiles.MaxBytes + 1), default));
            Assert.False(File.Exists(Path.Combine(folder, "big.mp4")));
            Assert.Empty(Directory.GetFiles(folder, "*.part"));
        }
        finally { WallpaperFiles.Folder = before; if (Directory.Exists(folder)) Directory.Delete(folder, true); }
    }

    private sealed class ZeroStream(long length) : Stream
    {
        private long _left = length;
        public override bool CanRead => true; public override bool CanSeek => false; public override bool CanWrite => false;
        public override long Length => length; public override long Position { get => length - _left; set => throw new NotSupportedException(); }
        public override int Read(byte[] buffer, int offset, int count) { var n = (int)Math.Min(count, _left); Array.Clear(buffer, offset, n); _left -= n; return n; }
        public override void Flush() { } public override long Seek(long o, SeekOrigin s) => throw new NotSupportedException();
        public override void SetLength(long v) => throw new NotSupportedException(); public override void Write(byte[] b, int o, int c) => throw new NotSupportedException();
    }

    [Fact]
    public void AutoSlideTimesAreClampedAndReachThePanel() => WithConfig("""
        {"display":{"slideSec":99999},
         "pages":[{"id":"a","title":"A","slideSec":-3,"widgets":[]},{"id":"b","title":"B","slideSec":15,"widgets":[]},{"id":"c","title":"C","widgets":[]}]}
        """, store =>
    {
        var config = store.Get();
        Assert.Equal(3600, config.Display.SlideSec);
        Assert.Equal([0, 15, null], config.Pages.Select(p => p.SlideSec).ToArray());
        var json = System.Text.Json.JsonSerializer.Serialize(config.ToPublic(), new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web));
        Assert.Contains("\"slideSec\":15", json);
    });
}
