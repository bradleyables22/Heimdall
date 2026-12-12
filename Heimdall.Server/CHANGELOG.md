# HeimdallFramework.Server changelog

## [5.1.3] - Unreleased

- Carries forward explicit pre-invocation antiforgery rejection markers for safe browser recovery, including Functions hosting.

## [5.1.2] - Unreleased

- Added explicit antiforgery rejection signals and bounded browser recovery without replaying business-validation failures.
- Added page-level cross-origin credentials for invocations, token requests, and SSE, retaining same-origin defaults.
- Documented shared Functions keys and per-page endpoint configuration with cross-origin regression coverage.

## [5.1.1] - Unreleased

- Extracted content, antiforgery, and Bifrost HTTP handlers from ASP.NET Core endpoint registration.
- Added `HeimdallRequestPipeline` for hosts supplying a live `HttpContext`, including the new isolated-worker Functions adapter.
- Direct host dispatch rejects endpoint rate-limit policies that require ASP.NET Core endpoint middleware.

## [5.1.0] - 2026-11-07

### Changed

- Updated the transitive `HeimdallFramework.Rendering` dependency to 5.1.0 so Server applications receive the shared fluent attribute API, Razor Tag Helper, and typed Blazor content adapters.

## [4.0.1] - 2026-11-05

### Added

- Added `AddHeimdallInvocationAssembly` registration for reusable libraries, with `AddHeimdallAssembly` compatibility aliases.

### Changed

- Adopted invocation names for endpoints, errors, and telemetry; legacy request routes and headers remain supported.

### Fixed

- Fixed single and repeated form values binding to collection properties and parameters, including form field aliases.

## [4.0.0]

### Added

- Moved the `Html` core, `FluentHtml` builder APIs, and typed Heimdall markup-authoring helpers to the transitive `HeimdallFramework.Rendering` package. The Server package retains the execution and integration pipeline.
- Added support for concrete `IHtmlContent` return types, `Task<THtml>` and `ValueTask<THtml>` content actions, `IHtmlAsyncContent` rendering, async HTML materialization, and async-aware Bifrost/static-page output.
- Added async callback overloads across the FluentHtml element, fragment, and nested builder helpers, with recursive async rendering for nested HTML content.
- Added opt-in static Razor component rendering through `AddHeimdallBlazor()` and `IHeimdallBlazorRenderer`, including component parameters, dependency injection, and asynchronous component initialization without creating a Blazor circuit.
- Added `Bifrost.SubscribedTopics` as a read-only snapshot of topics with active local subscribers.
- Added `Bifrost.DisconnectSubscribers(topic, reason)` for terminal local subscriber disconnects without browser reconnect.
- Added `AddBifrostTopicAuthHandler<THandler>()` and `IBifrostTopicAuthHandler` for DI-backed, async authorization across multiple topic families.
- Added the local `IBifrostConnectionStore`, `BifrostConnectionSelector`, and `BifrostConnectionInfo` APIs for inspecting, enriching, and selectively disconnecting active Bifrost connections.
- Added `AddBifrostConnectionHandler<THandler>()` plus inline authenticated/disconnected callbacks for scoped Bifrost connection lifecycle integration.
- Added native ASP.NET Core `[EnableRateLimiting]` and `[DisableRateLimiting]` support for Heimdall content invocations, including declaring-type metadata and shared-endpoint action selection before rate-limiter middleware.

## [3.0.9] - 2026-08-30

### Added

- Added multipart content-action binding for form payloads and `IFormFile`, `IFormFileCollection`, array, and generic file collection parameters.
- Added typed FluentHtml helpers for multipart forms and native file-input attributes, with ASP.NET Core request-size and form-limit metadata support.
- Added `LocalizeTime` for absolute `DateTimeOffset` and UTC/local `DateTime` values with validated C#-style formats and server-rendered fallback text.
- Added ordered `<mutation>` response directives and fluent builders for attributes, classes, and Heimdall state across self, subtree, and selector scopes.
- Added push/replace history response helpers and fluent page-lifecycle trigger helpers for document-visible and online behavior.
- Added `Lang` and scoped transitions between FluentHtml element/fragment builders and Heimdall builders.
- Added global `EnableAntiforgery` configuration and native `[RequireAntiforgeryToken]` metadata at the action or declaring-type level. Global opt-out also covers Bifrost token minting and does not require antiforgery services or middleware.
- Added the bounded `HeimdallClientInfo` framework parameter alongside normal payload and `HttpContext` binding.
- Added public OpenTelemetry-compatible activity and metric names for content actions and Bifrost.
- Added `Bifrost.HasSubscribers(topic)` as an instantaneous local-instance optimization hint.

### Fixed

- Returned consistent `400 Bad Request` or `413 Payload Too Large` results for malformed multipart bodies, missing required files, and ASP.NET Core request/form-limit violations before invoking application actions.
- Resolved antiforgery services only when validation is enabled, allowing globally disabled action and Bifrost flows to run without `AddAntiforgery()` or `UseAntiforgery()`.
- Disposed Bifrost request-abort registrations and kept unsubscribe cleanup safe when connections close.

## [3.0.8] - 2026-08-01

### Fixed

- Made content-action identifiers case-insensitive throughout registration and resolution.

## [3.0.7] - 2026-07-19

### Added

- Request synchronization, cancellation, lifecycle events, swap hooks, native command helpers, and `IHtmlContent.ToHtmlString()`.
