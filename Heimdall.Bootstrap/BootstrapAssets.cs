using Microsoft.AspNetCore.Http;

namespace Heimdall.Bootstrap;

/// <summary>URLs and theme selection for this package's ASP.NET Core static web assets.</summary>
/// <remarks>Load one stylesheet and optionally the shared JavaScript bundle. No assets are injected automatically.</remarks>
public static class BootstrapAssets
{
    /// <summary>The bundled Bootstrap release, independent of the NuGet package version.</summary>
    public const string BootstrapVersion = "5.3.9";

    /// <summary>The application-relative RCL asset root.</summary>
    public const string ContentRoot = "/_content/HeimdallFramework.Bootstrap";

    /// <summary>All bundled themes, including unthemed Bootstrap. The collection is read-only.</summary>
    public static IReadOnlyList<BootstrapTheme> Themes { get; } = Array.AsReadOnly(Enum.GetValues<BootstrapTheme>());

    /// <summary>Returns a minified stylesheet URL for the selected theme and writing direction.</summary>
    /// <param name="theme">Default Bootstrap or one of the bundled themes.</param>
    /// <param name="rtl">Whether to select the right-to-left stylesheet. Also set dir="rtl" on the document.</param>
    /// <param name="pathBase">The host application's Request.PathBase, if hosted under a subdirectory.</param>
    /// <returns>A root-relative, path-base-aware static web asset URL.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The theme value is not defined.</exception>
    public static string Stylesheet(BootstrapTheme theme = BootstrapTheme.Default, bool rtl = false, PathString pathBase = default)
    {
        if (!Enum.IsDefined(theme)) throw new ArgumentOutOfRangeException(nameof(theme));
        var name = theme == BootstrapTheme.Default
            ? "default/bootstrap"
            : "midnight/" + System.Text.Json.JsonNamingPolicy.KebabCaseLower.ConvertName(theme.ToString());
        return AssetPath($"/css/{name}{(rtl ? ".rtl" : "")}.min.css", pathBase);
    }

    /// <summary>Returns the shared minified Bootstrap JavaScript bundle URL. The bundle includes Popper.</summary>
    /// <param name="pathBase">The host application's Request.PathBase, if hosted under a subdirectory.</param>
    /// <returns>A root-relative, path-base-aware static web asset URL.</returns>
    public static string JavaScript(PathString pathBase = default) => AssetPath("/js/bootstrap.bundle.min.js", pathBase);

    private static string AssetPath(string asset, PathString pathBase)
        => pathBase.Add(new PathString(ContentRoot + asset)).ToUriComponent();
}

/// <summary>The bundled Bootstrap 5.3.9 and custom stylesheets. Each theme includes both LTR and RTL CSS.</summary>
public enum BootstrapTheme
{
    /// <summary>Default Bootstrap.</summary>
    Default,
    /// <summary>Midnight Original, a dark-only theme. Set data-bs-theme="dark" on the document.</summary>
    Midnight = 27,
    /// <summary>Midnight Arctic Berry, a dark-only theme.</summary>
    MidnightArcticBerry,
    /// <summary>Midnight Black Cherry, a dark-only theme.</summary>
    MidnightBlackCherry,
    /// <summary>Midnight Black Forest, a dark-only theme.</summary>
    MidnightBlackForest,
    /// <summary>Midnight Blackberry, a dark-only theme.</summary>
    MidnightBlackberry,
    /// <summary>Midnight Blood Orange, a dark-only theme.</summary>
    MidnightBloodOrange,
    /// <summary>Midnight Blue Lagoon, a dark-only theme.</summary>
    MidnightBlueLagoon,
    /// <summary>Midnight Blue Raspberry, a dark-only theme.</summary>
    MidnightBlueRaspberry,
    /// <summary>Midnight Blueberry, a dark-only theme.</summary>
    MidnightBlueberry,
    /// <summary>Midnight Caramel, a dark-only theme.</summary>
    MidnightCaramel,
    /// <summary>Midnight Cherry Lime, a dark-only theme.</summary>
    MidnightCherryLime,
    /// <summary>Midnight Cherry, a dark-only theme.</summary>
    MidnightCherry,
    /// <summary>Midnight Coconut, a dark-only theme.</summary>
    MidnightCoconut,
    /// <summary>Midnight Dragon Fruit, a dark-only theme.</summary>
    MidnightDragonFruit,
    /// <summary>Midnight Espresso, a dark-only theme.</summary>
    MidnightEspresso,
    /// <summary>Midnight Grape Lemon, a dark-only theme.</summary>
    MidnightGrapeLemon,
    /// <summary>Midnight Licorice, a dark-only theme.</summary>
    MidnightLicorice,
    /// <summary>Midnight Lime, a dark-only theme.</summary>
    MidnightLime,
    /// <summary>Midnight Mango Lime, a dark-only theme.</summary>
    MidnightMangoLime,
    /// <summary>Midnight Matcha, a dark-only theme.</summary>
    MidnightMatcha,
    /// <summary>Midnight Mint, a dark-only theme.</summary>
    MidnightMint,
    /// <summary>Midnight Orange, a dark-only theme.</summary>
    MidnightOrange,
    /// <summary>Midnight Peach, a dark-only theme.</summary>
    MidnightPeach,
    /// <summary>Midnight Pineapple, a dark-only theme.</summary>
    MidnightPineapple,
    /// <summary>Midnight Strawberry Kiwi, a dark-only theme.</summary>
    MidnightStrawberryKiwi,
    /// <summary>Midnight Watermelon, a dark-only theme.</summary>
    MidnightWatermelon,
}
