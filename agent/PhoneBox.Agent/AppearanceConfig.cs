namespace PhoneBox.Agent;

/// <summary>Optional appearance overrides. Null means inherit; the default preset restores the original renderer.</summary>
public sealed class AppearanceConfig
{
    public string? Style { get; set; }
    public string? Font { get; set; }
    public int? FontScale { get; set; }
    public int? Radius { get; set; }
    public int? Gap { get; set; }
    public int? Padding { get; set; }
    public int? PagePadding { get; set; }
    public bool? Border { get; set; }
    public bool? Shadow { get; set; }
    public string? Wallpaper { get; set; }
    /// <summary>Which part of a picture or clip wallpaper stays in view, in percent (0 to 100), and how far it is zoomed in (100 to 300).</summary>
    public int? WallpaperX { get; set; }
    public int? WallpaperY { get; set; }
    public int? WallpaperZoom { get; set; }

    /// <summary>The built-in wallpapers in the panel's appearance.js; only their ids are stored, never CSS or URLs.</summary>
    internal static readonly string[] Wallpapers =
        ["none", "moonlit", "royal", "frost", "bliss", "witching", "nord", "mocha", "dracula", "tokyo", "rosepine", "blueprint", "aurora", "nebula", "sunrays", "nightdrive", "neoncity", "ambient"];

    internal void Normalize(bool widget = false)
    {
        Style = Style is "default" or "cards" or "flat" or "borderless" or "glass" or "seamless" ? Style : null;
        Font = Font is "default" or "sans" or "rounded" or "condensed" or "serif" or "mono" ? Font : null;
        FontScale = FontScale is { } s ? Math.Clamp(s, 50, 200) : null;
        Radius = Bound(Radius, 32);
        Gap = widget ? null : Bound(Gap, 24);
        Padding = Bound(Padding, 24);
        PagePadding = widget ? null : Bound(PagePadding, 32);
        Wallpaper = !widget && Wallpaper is { } w && (Wallpapers.Contains(w) || WallpaperFiles.IsId(w)) ? w : null;
        WallpaperX = widget ? null : Bound(WallpaperX, 100);
        WallpaperY = widget ? null : Bound(WallpaperY, 100);
        WallpaperZoom = !widget && WallpaperZoom is { } z ? Math.Clamp(z, 100, 300) : null;
    }
    private static int? Bound(int? value, int max) => value is { } n ? Math.Clamp(n, 0, max) : null;
    public AppearanceConfig Clone() => (AppearanceConfig)MemberwiseClone();
}
