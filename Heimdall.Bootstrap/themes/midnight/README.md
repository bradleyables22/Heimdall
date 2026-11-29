# Midnight 2.0

Midnight is Bradley Ables's custom dark Bootstrap theme. It is part of this project's MIT-licensed
code, separate from the bundled Bootswatch themes. Bootstrap retains its upstream MIT license.

`theme.css` is the editable override source supplied with Midnight 2.0. The original `midnight.scss`
contains CSS-compatible overrides rather than a Bootstrap Sass build, so this repository maintains
one CSS source. The original distribution targeted Bootstrap 5.3.6; this package composes the
overrides with its pinned Bootstrap 5.3.8 assets and shared JavaScript bundle.

Select `BootstrapTheme.Midnight`, load only that stylesheet, and set `data-bs-theme="dark"` on
the document's `html` element. The theme is dark-only. Select `rtl: true` and set `dir="rtl"`
for right-to-left content. No gallery-specific styles or demo JavaScript are shipped.

From the repository root:

```sh
node Heimdall.Bootstrap/tools/build-midnight.mjs
node --test Heimdall.Bootstrap/tools/midnight-assets.test.mjs
dotnet test Heimdall.Bootstrap.Tests/Heimdall.Bootstrap.Tests.csproj
```

The offline builder writes both complete stylesheets under `wwwroot/css/midnight` and updates
their manifest hashes. The upstream refresh script uses the same composition function. Commit
the source, generated assets, and manifest together. Normal .NET builds never regenerate assets.

The RTL generator mirrors the source's physical `padding-right` declarations. If future edits
introduce other physical directional declarations, extend the transformation and RTL checks.
Prefer logical properties such as `padding-inline` when the same rule works in both directions.
