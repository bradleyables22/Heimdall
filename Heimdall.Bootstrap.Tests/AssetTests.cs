using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.AspNetCore.Http;

namespace Heimdall.Bootstrap.Tests;

public class AssetTests
{
    private static readonly string Vendored = Path.Combine(AppContext.BaseDirectory, "Vendored");

    [Fact]
    public void EveryCatalogThemeHasBothStylesheetsAndExactlyOneSharedJavaScriptBundle()
    {
        using var manifest = JsonDocument.Parse(File.ReadAllText(Path.Combine(Vendored, "assets-manifest.json")));
        var themeNames = manifest.RootElement.GetProperty("themes").EnumerateArray().Select(t => t.GetString()).ToArray();
        Assert.Equal(themeNames.Length + 1, BootstrapAssets.Themes.Count);
        foreach (var theme in BootstrapAssets.Themes)
        {
            if (theme != BootstrapTheme.Default) Assert.Contains(theme.ToString().ToLowerInvariant(), themeNames);
            foreach (var rtl in new[] { false, true })
            {
                var url = BootstrapAssets.Stylesheet(theme, rtl);
                Assert.StartsWith(BootstrapAssets.ContentRoot + "/css/", url);
                var file = LocalAsset(url);
                Assert.True(File.Exists(file), $"Missing stylesheet for {theme}, rtl={rtl}: {file}");
                Assert.Contains(BootstrapAssets.BootstrapVersion, File.ReadAllText(file));
            }
        }
        Assert.Equal(BootstrapAssets.Themes.Count * 2, Directory.GetFiles(Path.Combine(Vendored, "wwwroot"), "*.css", SearchOption.AllDirectories).Length);
        Assert.Single(Directory.GetFiles(Path.Combine(Vendored, "wwwroot"), "*.js", SearchOption.AllDirectories));
        var javascript = File.ReadAllText(LocalAsset(BootstrapAssets.JavaScript()));
        Assert.Contains("Bootstrap v" + BootstrapAssets.BootstrapVersion, javascript);
        Assert.Contains("createPopper", javascript);
    }

    [Fact]
    public void AssetUrlsRespectApplicationPathBaseAndRejectUndefinedThemes()
    {
        Assert.Equal("/_content/HeimdallFramework.Bootstrap/css/default/bootstrap.min.css", BootstrapAssets.Stylesheet());
        Assert.Equal("/portal/_content/HeimdallFramework.Bootstrap/css/darkly/bootstrap.rtl.min.css",
            BootstrapAssets.Stylesheet(BootstrapTheme.Darkly, rtl: true, new PathString("/portal")));
        Assert.Equal("/portal/_content/HeimdallFramework.Bootstrap/js/bootstrap.bundle.min.js",
            BootstrapAssets.JavaScript(new PathString("/portal/")));
        Assert.Equal("/my%20app/_content/HeimdallFramework.Bootstrap/js/bootstrap.bundle.min.js",
            BootstrapAssets.JavaScript(new PathString("/my app")));
        Assert.Throws<ArgumentOutOfRangeException>(() => BootstrapAssets.Stylesheet((BootstrapTheme)999));
    }

    [Fact]
    public void VendoredAssetsMatchPinnedHashesAndDoNotReferenceMissingSourceMaps()
    {
        using var manifest = JsonDocument.Parse(File.ReadAllText(Path.Combine(Vendored, "assets-manifest.json")));
        Assert.Equal(BootstrapAssets.BootstrapVersion, manifest.RootElement.GetProperty("bootstrap").GetString());
        Assert.Equal(BootstrapAssets.BootswatchVersion, manifest.RootElement.GetProperty("bootswatch").GetString());
        foreach (var file in manifest.RootElement.GetProperty("files").EnumerateArray())
        {
            var name = file.GetProperty("path").GetString()!;
            var bytes = File.ReadAllBytes(Path.Combine(Vendored, name));
            Assert.Equal(file.GetProperty("sha256").GetString(), Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant());
            if (name.StartsWith("wwwroot/", StringComparison.Ordinal))
                Assert.DoesNotContain("sourceMappingURL=", System.Text.Encoding.UTF8.GetString(bytes));
        }
    }

    private static string LocalAsset(string url) => Path.Combine(Vendored, "wwwroot", url[(BootstrapAssets.ContentRoot.Length + 1)..]);
}
