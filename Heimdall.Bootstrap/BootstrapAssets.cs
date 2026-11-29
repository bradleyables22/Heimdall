using Microsoft.AspNetCore.Http;

namespace Heimdall.Bootstrap;

/// <summary>URLs and theme selection for this package's ASP.NET Core static web assets.</summary>
/// <remarks>Load one stylesheet and optionally the shared JavaScript bundle. No assets are injected automatically.</remarks>
public static class BootstrapAssets
{
    /// <summary>The bundled Bootstrap release, independent of the NuGet package version.</summary>
    public const string BootstrapVersion = "5.3.8";

    /// <summary>The bundled Bootswatch release.</summary>
    public const string BootswatchVersion = "5.3.8";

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
        return AssetPath($"/css/{theme.ToString().ToLowerInvariant()}/bootstrap{(rtl ? ".rtl" : "")}.min.css", pathBase);
    }

    /// <summary>Returns the shared minified Bootstrap JavaScript bundle URL. The bundle includes Popper.</summary>
    /// <param name="pathBase">The host application's Request.PathBase, if hosted under a subdirectory.</param>
    /// <returns>A root-relative, path-base-aware static web asset URL.</returns>
    public static string JavaScript(PathString pathBase = default) => AssetPath("/js/bootstrap.bundle.min.js", pathBase);

    private static string AssetPath(string asset, PathString pathBase)
        => pathBase.Add(new PathString(ContentRoot + asset)).ToUriComponent();
}

/// <summary>The bundled Bootstrap 5.3.8, Bootswatch, and custom stylesheets. Each theme includes both LTR and RTL CSS.</summary>
public enum BootstrapTheme
{
    /// <summary>Default Bootstrap.</summary>
    Default,
    /// <summary>Brite.</summary>
    Brite,
    /// <summary>Cerulean.</summary>
    Cerulean,
    /// <summary>Cosmo.</summary>
    Cosmo,
    /// <summary>Cyborg.</summary>
    Cyborg,
    /// <summary>Darkly.</summary>
    Darkly,
    /// <summary>Flatly.</summary>
    Flatly,
    /// <summary>Journal.</summary>
    Journal,
    /// <summary>Litera.</summary>
    Litera,
    /// <summary>Lumen.</summary>
    Lumen,
    /// <summary>Lux.</summary>
    Lux,
    /// <summary>Materia.</summary>
    Materia,
    /// <summary>Minty.</summary>
    Minty,
    /// <summary>Morph.</summary>
    Morph,
    /// <summary>Pulse.</summary>
    Pulse,
    /// <summary>Quartz.</summary>
    Quartz,
    /// <summary>Sandstone.</summary>
    Sandstone,
    /// <summary>Simplex.</summary>
    Simplex,
    /// <summary>Sketchy.</summary>
    Sketchy,
    /// <summary>Slate.</summary>
    Slate,
    /// <summary>Solar.</summary>
    Solar,
    /// <summary>Spacelab.</summary>
    Spacelab,
    /// <summary>Superhero.</summary>
    Superhero,
    /// <summary>United.</summary>
    United,
    /// <summary>Vapor.</summary>
    Vapor,
    /// <summary>Yeti.</summary>
    Yeti,
    /// <summary>Zephyr.</summary>
    Zephyr,
    /// <summary>Midnight 2.0, a dark-only theme. Set data-bs-theme="dark" on the document.</summary>
    Midnight
}
