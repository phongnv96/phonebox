using System.Text.RegularExpressions;

namespace PhoneBox.Agent;

/// <summary>
/// Wallpapers the user drops into the "wallpapers" folder next to config.json. Only a file's name is ever stored in the
/// config ("file:name.mp4") and only a name that is a plain file in that folder is ever served, so no path, URL or
/// other file can be reached through it.
/// </summary>
internal static partial class WallpaperFiles
{
    internal const long MaxBytes = 200L * 1024 * 1024;
    internal const int MaxFiles = 100;
    internal static string Folder { get; set; } = Path.Combine(AppPaths.ConfigDir, "wallpapers");

    [GeneratedRegex(@"^[^\/:*?""<>|\x00-\x1f]{1,80}\.(png|jpe?g|webp|gif|mp4|webm)$", RegexOptions.IgnoreCase)]
    private static partial Regex NameRule();

    /// <summary>"file:name.ext" with a name that cannot leave the folder; the file need not exist (it may be added later).</summary>
    internal static bool IsId(string? id) => id is { } s && s.StartsWith("file:", StringComparison.Ordinal) && IsName(s[5..]);

    internal static bool IsName(string name) => NameRule().IsMatch(name) && name == name.Trim() && !name.StartsWith('.');

    internal static string TypeOf(string name) => Path.GetExtension(name).ToLowerInvariant() switch
    {
        ".png" => "image/png", ".jpg" or ".jpeg" => "image/jpeg", ".webp" => "image/webp", ".gif" => "image/gif",
        ".mp4" => "video/mp4", _ => "video/webm",
    };

    /// <summary>The file for a name, or null: not a valid name, not there, or too big to send to a phone.</summary>
    internal static FileInfo? Find(string name)
    {
        if (!IsName(name)) return null;
        try
        {
            var file = new FileInfo(Path.Combine(Folder, name));
            return file.Exists && file.Length <= MaxBytes && !file.Attributes.HasFlag(FileAttributes.ReparsePoint) ? file : null;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }
    }

    /// <summary>Stores an upload under its own name, replacing a file already called that (one entry per name); null when it is over the size limit.</summary>
    internal static async Task<string?> SaveAsync(string name, Stream body, CancellationToken ct)
    {
        Directory.CreateDirectory(Folder);
        if (!IsName(name)) return null;
        var temp = Path.Combine(Folder, "." + Guid.NewGuid().ToString("N") + ".part");
        try
        {
            await using (var output = File.Create(temp))
            {
                var buffer = new byte[81920];
                long total = 0;
                int read;
                while ((read = await body.ReadAsync(buffer, ct)) > 0)
                {
                    total += read;
                    if (total > MaxBytes) return null;
                    await output.WriteAsync(buffer.AsMemory(0, read), ct);
                }
            }
            File.Move(temp, Path.Combine(Folder, name), overwrite: true);
            return name;
        }
        finally { File.Delete(temp); }
    }

    internal static string[] List()
    {
        try
        {
            Directory.CreateDirectory(Folder);
            return new DirectoryInfo(Folder).EnumerateFiles().Where(f => Find(f.Name) is not null).Select(f => f.Name)
                .OrderBy(n => n, StringComparer.OrdinalIgnoreCase).Take(MaxFiles).ToArray();
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return []; }
    }
}
