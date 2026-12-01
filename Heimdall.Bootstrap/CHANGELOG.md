# HeimdallFramework.Bootstrap changelog

## Unreleased

- Added the Bootstrap 5.3.9 `Modal.Xxl` sizing helper.

- Updated bundled Bootstrap CSS and JavaScript to 5.3.9; Midnight downloads use descriptive hyphenated filenames.

- Added all 26 Midnight collection flavors with typed selection and LTR/RTL assets; refreshed Midnight Original.

- Added the custom Midnight 2.0 dark theme with typed selection and Bootstrap 5.3.8 LTR/RTL assets.

- Converted the package to an ASP.NET Core Razor Class Library, still independent of other Heimdall packages.
- Bundled Bootstrap 5.3.8 and Midnight in minified LTR/RTL variants, plus one shared
  Bootstrap JavaScript bundle including Popper. Added upstream licenses and a reproducible asset manifest.
- Added BootstrapTheme and BootstrapAssets for typed theme selection and path-base-aware static asset URLs.

- Supports .NET 8+ with .NET 8 and .NET 10 targets and no dependencies on other Heimdall packages.
- Enabled XML documentation, including every public class, enum member, and class constant.
- Fixed class composition across HTML whitespace and documented that class order does not affect CSS specificity.
- Fixed the unqualified zero offset to return an empty string; responsive zero offsets still emit reset classes.
- Added responsive column, flex, object-fit, offcanvas, and print helpers; form, navigation, and progress classes;
  placeholders, focus rings, icon links, links, carousel, collapse, tooltip, popover, and standalone close-button groups.
- Added framework-neutral Bootstrap attribute names and toggle, dismiss, and color-mode values.
- Added Base aliases for Modal and Toast while preserving all shipped constant values and existing public types.
- Added Bootstrap 5.3.8 compatibility tests, boundary tests, usage recipes, and legacy navbar/close-button guidance.

## [5.0.1] - 2026-06-24

### Changed

- Updated package icon and package metadata assets.

## [5.0.0] - 2026-04-16

### Added

- Initial strongly typed Bootstrap helper package.
