# Third-party assets

This package redistributes Bootstrap 5.3.9 under its MIT license.
Bootstrap's shared JavaScript bundle includes Popper 2.11.8, also MIT licensed.

- Bootstrap: https://github.com/twbs/bootstrap/tree/v5.3.9 — see `licenses/bootstrap.txt`.
- Popper: https://github.com/floating-ui/floating-ui/tree/v2.11.8 — see `licenses/popper.txt`.

Upstream copyright/license banners are retained in distributed assets. Source-map annotations are
removed because source maps are not shipped. Upstream stylesheets and JavaScript are otherwise unchanged.
Midnight combines the default Bootstrap stylesheets with the project-owned Midnight collection styles;
its RTL variant mirrors the styles' directional padding and select arrow positioning.
The bundled CSS and JavaScript themselves are served locally.

The source repository's `assets-manifest.json` records asset provenance and SHA-256 hashes of all
vendored files. Maintainers can refresh the pinned release explicitly with
`node Heimdall.Bootstrap/tools/update-assets.mjs`. Normal restore/build/pack operations do not download assets.
Custom themes are supplied as prebuilt CSS; the refresh preserves those files and updates their hashes.
