# Pinned compatibility fixtures

- `bootstrap-5.3.8.css`: unmodified upstream Bootstrap 5.3.8 distribution CSS from
  https://raw.githubusercontent.com/twbs/bootstrap/v5.3.8/dist/css/bootstrap.css
- `carousel-5.3.8.js`: upstream carousel source from
  https://raw.githubusercontent.com/twbs/bootstrap/v5.3.8/js/src/carousel.js
- `BOOTSTRAP-LICENSE`: upstream MIT license. Fixtures are test-only and are not shipped in the NuGet package.
- `constants-5.0.1.json`: the 420 shipped class constants before modernization. Intentional new constants
  do not require updating this baseline; it protects existing output values.

Tests run offline. Update the pinned sources deliberately when changing the supported Bootstrap baseline,
retaining their license and reviewing removed selectors. CSS selector presence is a vocabulary check;
it does not prove correct HTML structure, accessibility, or JavaScript behavior. The only legacy selector
exception is `Navbar.Light`; the carousel `slide` marker is checked against the JavaScript fixture.

Run `dotnet test Heimdall.Bootstrap.Tests/Heimdall.Bootstrap.Tests.csproj` from the repository root.
