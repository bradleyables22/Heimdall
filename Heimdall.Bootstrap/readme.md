# HeimdallFramework.Bootstrap

`HeimdallFramework.Bootstrap` provides strongly typed Bootstrap 5.3 helpers, Bootstrap assets, and 26 Midnight theme flavors in one Razor Class Library for ASP.NET Core.

The package supports **ASP.NET Core on .NET 8+**, with .NET 8 and .NET 10 targets and XML documentation for IntelliSense. It does not depend on any other Heimdall package. Use the helpers in Razor, Blazor, or an HTML builder, and serve the included assets through ASP.NET Core's standard static web asset support. It does not inject markup, select a theme, or initialize components automatically.

The compatibility baseline is unmodified Bootstrap **5.3.9**. Tests check emitted classes against pinned upstream CSS. Custom Sass builds may change the available utility classes and scales. The package version is independent of the Bootstrap asset version.

## Install

```bash
dotnet add package HeimdallFramework.Bootstrap
```

## Load a theme and the shared JavaScript bundle

Enable static file serving in the host application. This works on both supported targets:

```csharp
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
app.UseStaticFiles();
// Map the application's pages/endpoints here.
app.Run();
```

On .NET 9+ hosts using static asset endpoints, `app.MapStaticAssets()` is also supported.
RCL assets are available in Development and are copied into published applications. When running an
unpublished build in another environment, call `builder.WebHost.UseStaticWebAssets()` before `Build()`.
If hosting beneath a URL prefix, configure the host's path base before its static file middleware.

For a Razor layout:

```razor
@using Heimdall.Bootstrap
<link rel="stylesheet" href="@BootstrapAssets.Stylesheet(BootstrapTheme.Midnight, pathBase: Context.Request.PathBase)" />
<script src="@BootstrapAssets.JavaScript(Context.Request.PathBase)"></script>
```

Place the stylesheet in the document head and the script before the closing body tag (or use `defer`).
Load **one** stylesheet: Midnight replaces the default Bootstrap CSS. All themes share the
**one Bootstrap bundle**, which includes Popper. Omit JavaScript for pages using only CSS features.

```csharp
BootstrapAssets.Stylesheet();                         // default Bootstrap
BootstrapAssets.Stylesheet(BootstrapTheme.Midnight);   // custom theme; set data-bs-theme="dark"
BootstrapAssets.Stylesheet(BootstrapTheme.Midnight, rtl: true); // also set dir="rtl" on the document
BootstrapAssets.Themes;                               // read-only theme catalog
```

The URLs follow these stable paths:

```text
/_content/HeimdallFramework.Bootstrap/css/default/bootstrap.min.css
/_content/HeimdallFramework.Bootstrap/css/midnight/midnight.min.css
/_content/HeimdallFramework.Bootstrap/css/midnight/midnight.rtl.min.css
/_content/HeimdallFramework.Bootstrap/js/bootstrap.bundle.min.js
```

`Stylesheet` and `JavaScript` accept ASP.NET Core's `PathString` for subdirectory hosting. In Blazor,
use the same helpers with the application's configured path base; `Context.Request` in the example
above is specific to Razor views/pages. Hosts using fingerprinted static assets can resolve these paths
through their normal ASP.NET Core asset collection.

Included themes: Default and the 26 Midnight flavors listed below. Every theme includes minified LTR and RTL CSS. Browsers download only
the files the page loads, not every theme in the package.

Assets are pinned to Bootstrap **5.3.9** and included in the package; builds do not download
them. See `THIRD-PARTY-NOTICES.md` for licenses. Source maps and Sass sources are not included.

## Midnight

The Midnight collection contains 26 dark-only flavors. Set `data-bs-theme="dark"` on the `<html>` element and load
`BootstrapAssets.Stylesheet(BootstrapTheme.Midnight)` as the only stylesheet. Use `rtl: true`
and `dir="rtl"` for right-to-left layouts. Interactive components use the same shared bundle.

The collection was supplied on Bootstrap 5.3.6. Its theme styles are packaged with the project's
Bootstrap 5.3.9 base in complete LTR/RTL stylesheets. Custom themes are maintained
by replacing their compiled CSS and updating the manifest hashes. The upstream asset refresh
preserves custom theme files. No editable theme sources or theme-specific build tools are required.


| Flavor | Theme selection |
| --- | --- |
| Arctic Berry | `BootstrapTheme.MidnightArcticBerry` |
| Black Cherry | `BootstrapTheme.MidnightBlackCherry` |
| Black Forest | `BootstrapTheme.MidnightBlackForest` |
| Blackberry | `BootstrapTheme.MidnightBlackberry` |
| Blood Orange | `BootstrapTheme.MidnightBloodOrange` |
| Blue Lagoon | `BootstrapTheme.MidnightBlueLagoon` |
| Blue Raspberry | `BootstrapTheme.MidnightBlueRaspberry` |
| Blueberry | `BootstrapTheme.MidnightBlueberry` |
| Caramel | `BootstrapTheme.MidnightCaramel` |
| Cherry Lime | `BootstrapTheme.MidnightCherryLime` |
| Cherry | `BootstrapTheme.MidnightCherry` |
| Coconut | `BootstrapTheme.MidnightCoconut` |
| Dragon Fruit | `BootstrapTheme.MidnightDragonFruit` |
| Espresso | `BootstrapTheme.MidnightEspresso` |
| Grape Lemon | `BootstrapTheme.MidnightGrapeLemon` |
| Licorice | `BootstrapTheme.MidnightLicorice` |
| Lime | `BootstrapTheme.MidnightLime` |
| Mango Lime | `BootstrapTheme.MidnightMangoLime` |
| Matcha | `BootstrapTheme.MidnightMatcha` |
| Mint | `BootstrapTheme.MidnightMint` |
| Orange | `BootstrapTheme.MidnightOrange` |
| Original | `BootstrapTheme.Midnight` |
| Peach | `BootstrapTheme.MidnightPeach` |
| Pineapple | `BootstrapTheme.MidnightPineapple` |
| Strawberry Kiwi | `BootstrapTheme.MidnightStrawberryKiwi` |
| Watermelon | `BootstrapTheme.MidnightWatermelon` |

Download files use lowercase, hyphenated names: `midnight.min.css`, `midnight-dragon-fruit.min.css`,
and `midnight-cherry-lime.min.css`. RTL files add `.rtl` before `.min.css`.
Each file includes Bootstrap; load one theme stylesheet and set `data-bs-theme="dark"`.
These files can be served directly from a website, without .NET or a build step.

Original uses the existing `BootstrapTheme.Midnight` selection. All flavors use the shared JavaScript bundle.

## Compose classes

```csharp
using Bs = Heimdall.Bootstrap.Bootstrap;

var button = Bs.Css(Bs.Btn.Primary, Bs.Btn.Sm); // btn btn-primary btn-sm
var columns = Bs.Css(Bs.Layout.ColSpan(12), Bs.Layout.ColSpan(6, Bs.Breakpoint.Md));
var toolbar = Bs.Css(Bs.Display.Flex, Bs.Flex.Grow(1), Bs.Spacing.Gap(2));
var printHidden = Bs.Display.Print(Bs.DisplayKind.None); // d-print-none
```

`Css` splits on HTML ASCII whitespace and removes duplicate tokens, preserving their first occurrence.
`CssOrdered` preserves duplicates and order. Neither resolves conflicting utilities: class attribute order
does not change CSS specificity or the stylesheet cascade. `Raw` is an escape hatch for custom classes;
it does not encode HTML. Your renderer remains responsible for attribute encoding.

## Base classes and modifiers

IntelliSense shows the exact value of each constant. Existing compound helpers keep their shipped outputs:

| Helper | Output | Usage |
| --- | --- | --- |
| `Btn.Primary` | `btn btn-primary` | Complete button styling |
| `Btn.Sm` | `btn-sm` | Add to a button |
| `Form.ControlSm` | `form-control form-control-sm` | Complete small text control styling |
| `Form.CheckInline` | `form-check-inline` | Add to `Form.Check` |
| `Form.ControlColor` | `form-control-color` | Add to `Form.Control` |
| `Nav.Underline` | `nav nav-underline` | Complete underline navigation styling |
| `FocusRing.Variant(Color.Primary)` | `focus-ring-primary` | Add to `FocusRing.Base` |
| `Offcanvas.At(Breakpoint.Lg)` | `offcanvas-lg` | Use instead of `Offcanvas.Base`; add a placement |
| `CloseButton.Base` | `btn-close` | Standalone close button |

`Modal.Base` and `Toast.Base` are aliases for the existing `ModalBase` and `ToastBase` constants.
The `Offcanvas` type remains instantiable for compatibility, but all its helpers are static.

## Responsive and modern Bootstrap coverage

- Layout: equal-width columns, spans, content-sized row columns, offsets, and gutters.
- Flex: direction, wrapping, ordering, fill, grow/shrink, alignment, and spacing across breakpoints.
- Display/media: responsive display, print display, and responsive object-fit.
- Forms: checks, reverse/inline layouts, checkbox buttons, color controls, and validation.
- Components: placeholders, focus rings, icon links, navigation, stacked progress, responsive offcanvas,
  carousel, collapse, tooltips, and popovers alongside the existing component groups.
- Attributes: `Attributes.Toggle`, `Target`, `Dismiss`, `Theme`, and other `data-bs-*` names, with
  `ToggleValues`, `DismissValues`, and `ThemeValues` for common values. These are plain strings usable
  with any renderer; they do not own UI state or install event handlers.

## Compatibility notes

- `Layout.Offset(0)` returns an empty string because Bootstrap has no unqualified `offset-0` class.
  This does not reset another offset. Use a responsive reset such as `Offset(0, Breakpoint.Md)` where appropriate.
- `Navbar.Light` remains available for compatibility but has no selector in Bootstrap 5.3.
  Use `data-bs-theme="light"` or `data-bs-theme="dark"`. `Navbar.Dark` is also retained as a legacy helper.
- `Btn.Close` keeps its legacy `btn btn-close` output; prefer `CloseButton.Base` for new close buttons.
- Tooltip and popover classes describe their templates. Bootstrap JavaScript requires explicit initialization
  of their triggers. Carousel's `Slide` class is a Bootstrap JavaScript marker rather than a CSS selector.
- Classes alone do not provide accessible labels, ARIA relationships, disabled behavior, or interaction state.

## Links

- [Documentation](https://heimdall-framework.org)
- [Source and issue tracker](https://github.com/bradleyables22/Heimdall)
- [NuGet package](https://www.nuget.org/packages/HeimdallFramework.Bootstrap)
- [MIT license](https://github.com/bradleyables22/Heimdall/blob/master/LICENSE)
