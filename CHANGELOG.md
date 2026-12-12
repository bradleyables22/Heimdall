# Changelog

Notable changes to the Heimdall solution are recorded here. Package-specific details live in each library project's changelog.

The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and released packages use semantic versioning.

## [5.1.3] - Unreleased

- Aligned Server and Web at 5.1.3 and the Functions preview at 1.0.4.
- Carries forward explicit antiforgery rejection markers and page-level credentials for browser invocations, CSRF, and SSE.

## [5.1.1] - Unreleased

- Added the reusable `HeimdallRequestPipeline` used by the isolated-worker Azure Functions adapter.
- Aligned `HeimdallFramework.Server` and `HeimdallFramework.Web` at 5.1.1.
- Prepared `HeimdallFramework.Functions` 1.0.1-preview against the 5.1.1 package set.

## [5.1.0] - 2026-11-07

### Added

- Added the complete `Heimdall` fluent API for Blazor `@attributes` and a shared `heimdall` Razor Tag Helper in `HeimdallFramework.Rendering`, with canonical output, immutable reuse, local-time fallbacks, fragment helpers, and typed Blazor content adapters.
- Added the public `Heimdall.attributes` registry for built-in and plugin trigger attributes, including application aliases, explicit overrides, undo, and plugin-owned cleanup.
- Added optional `heimdall-shortcuts.js` and `heimdall-shortcuts.min.js` assets that automatically enable the `hd-*` preset.
- Added plugin trigger aliases and shared plugin attribute readers/registration, including atomic rollback and cleanup.

### Changed

- Coordinated `HeimdallFramework.Rendering`, `HeimdallFramework.Server`, and `HeimdallFramework.Web` at version 5.1.0; Server depends on Rendering 5.1.0. Bootstrap remains 5.0.1.
- Updated the documentation website with complete fluent-authoring and attribute-shortcut references and related integration guidance.

### Fixed

- Preserved explicit `false` values for `PreventDefault`, `VisibleOnce`, and `SseDisable` so rendering adapters and repeated fluent setters can override defaults.

See [5.1.0 release notes](docs/releases/5.1.0.md) for package contents, setup, and upgrade guidance.

## [4.0.1] - 2026-11-05

### Added

- Added frontend plugins, typed plugin helpers, and reusable invocation assembly registration.

### Changed

- Adopted invocation naming across rendering, requests, and diagnostics, with compatibility aliases.

### Fixed

- Fixed single and repeated form values binding to collection properties and parameters.

## [4.0.0]

### Added

- Extracted the server-side `Html` core and `FluentHtml` builder APIs into the new `HeimdallFramework.Rendering` package. `HeimdallFramework.Server` depends on it transitively.
- Added concrete `IHtmlContent` return-type support across content actions, pages, static-site generation, and Bifrost, including `IHtmlAsyncContent` and async HTML materialization.
- Added async callback overloads across the FluentHtml element, fragment, and nested builder helpers, with recursive async rendering for nested HTML content.
- Added opt-in static Razor component rendering through `AddHeimdallBlazor()` and `IHeimdallBlazorRenderer`, including component parameters, dependency injection, and asynchronous component initialization without creating a Blazor circuit.
- Added the read-only `Bifrost.SubscribedTopics` snapshot for active local subscriber topics.
- Added terminal Bifrost subscriber disconnects that close local SSE connections without browser reconnects.
- Added DI-backed `AddBifrostTopicAuthHandler<THandler>()` registration for fail-closed, per-topic-family Bifrost authorization.
- Added the local Bifrost connection registry with selectable connection snapshots, mutable application metadata, and targeted disconnects.
- Added fluent DI and inline lifecycle handlers for authenticated and disconnected Bifrost connections with short-lived scoped callback services.

### Fixed

- Stopped Bifrost token `401` responses from automatically retrying SSE authentication requests; the affected subscription now closes with reason `auth-required`.

## [3.0.9] - 2026-08-30

### Added

- Added multipart form and file-upload support with typed file-input helpers, `IFormFile` binding, native ASP.NET Core form/request limits, and queued file snapshots.
- Added browser-local time rendering with C#-style formats, language boundaries, server fallbacks, lifecycle hooks, and localization across initial, action, OOB, and SSE HTML.
- Added ordered mutation directives for attributes, classes, and Heimdall state without replacing existing DOM nodes.
- Added browser history push/replace directives with root-relative normalization, lifecycle events, and managed Back/Forward handling.
- Added document-visible and online action triggers plus the client-only `heimdall:offline` event.
- Added global, declaring-type, and per-action antiforgery policy controls, including a complete client opt-out for non-cookie security models.
- Added bounded `HeimdallClientInfo` action binding, asynchronous request-header providers, and cancellable unauthorized-response handling.
- Added content-action and Bifrost diagnostics through `ActivitySource` and `System.Diagnostics.Metrics`, plus the local advisory `Bifrost.HasSubscribers` check.
- Added the native `Lang` fluent helper and transitions between normal FluentHtml and Heimdall-specific builders.

### Fixed

- Prevented replaced or stale requests from applying responses after a newer request owns the synchronization group.
- Corrected queue-latest payload behavior so form fields and files keep their submission snapshot while closest-state bindings refresh safely when execution begins and remain stable across antiforgery retries.
- Re-resolved selector targets after queued or OOB DOM replacement, cancelled requests whose direct target or state source disappeared, and preserved lifecycle target overrides.
- Kept disabled/busy UI state active until the current replacement request actually finishes.

## Package versions for 5.1.0

- `HeimdallFramework.Rendering` 5.1.0
- `HeimdallFramework.Server` 5.1.0
- `HeimdallFramework.Web` 5.1.0
- `HeimdallFramework.Bootstrap` 5.0.1 (unchanged)
