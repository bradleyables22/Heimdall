# Third-party assets

This package redistributes Bootstrap 5.3.8 and Bootswatch 5.3.8 under their MIT licenses.
Bootstrap's shared JavaScript bundle includes Popper 2.11.8, also MIT licensed.

- Bootstrap: https://github.com/twbs/bootstrap/tree/v5.3.8 — see `licenses/bootstrap.txt`.
- Bootswatch: https://github.com/thomaspark/bootswatch/tree/v5.3.8 — see `licenses/bootswatch.txt`.
- Popper: https://github.com/floating-ui/floating-ui/tree/v2.11.8 — see `licenses/popper.txt`.

Upstream copyright/license banners are retained in distributed assets. Source-map annotations are
removed because source maps are not shipped. Upstream stylesheets and JavaScript are otherwise unchanged.
Midnight combines the default Bootstrap stylesheets with the project-owned Midnight 2.0 overrides;
its RTL variant mirrors the overrides' directional padding. Midnight is not a Bootswatch theme.
Some Bootswatch stylesheets import Google Fonts; those fonts are not included in this package. Applications
needing fully offline rendering should choose a theme without external font imports or provide their own
font hosting and stylesheet customization. The bundled CSS and JavaScript themselves are served locally.

The source repository's `assets-manifest.json` records download URLs or local composition sources and SHA-256 hashes of all
vendored files. Maintainers can refresh the pinned release explicitly with
`node Heimdall.Bootstrap/tools/update-assets.mjs`. Normal restore/build/pack operations do not download assets.
