# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Purpose

A Windows Forms library that lets callers display OpenCvSharp `Mat` images on a `BitmapDisplayPanel` control (from `CDS.ImageDisplay.WinForms`). Handles stride alignment and pixel format conversion transparently.

## Build & Run

```powershell
# Build everything
dotnet build CDS.ImageDisplay.OpenCvSharp4.slnx

# Run the demo app
dotnet run --project CDS.ImageDisplay.OpenCvSharp4.Demo

# Run the tests (MTP runner, selected in global.json)
dotnet test --configuration Release
```

Unit tests (`CDS.ImageDisplay.OpenCvSharp4.Tests`, MSTest.Sdk/MTP) cover
`SetImage` pixel read-back (unaligned strides, sub-Mat ROIs), `MatImageSource`, and the histogram controls — wired into
`ci.yml` as of 2026-08-15. The Demo application still validates end-to-end
behaviour the tests don't reach: all supported image types and
stride-alignment edge cases visually.

## Architecture

Three projects:

- **CDS.ImageDisplay.OpenCvSharp4** — the library
- **CDS.ImageDisplay.OpenCvSharp4.Demo** — WinForms demo exe
- **CDS.ImageDisplay.OpenCvSharp4.Tests** — MSTest.Sdk/MTP unit tests

### Library internals

**`MatImageSource`** implements `IImageSource` (from `CDS.ImageDisplay.WinForms`) for a `Mat`. Supports `CV_8UC1` (grayscale), `CV_8UC3` (BGR), and `CV_8UC4` (BGRA).

**`ExtensionMethods`** (in the `OpenCvSharp` namespace — intentional, for discoverable call sites) exposes two entry points:
- `Mat.Show(title)` — opens a modal `ImageViewer` dialog
- `BitmapDisplayPanel.SetImage(Mat)` — displays a Mat on an existing panel

**`OverlayManagerExtensions`** and **`DrawingConversionExtensions`** (also in `OpenCvSharp`) are thin adapters: `OpenCvSharp`-typed overloads of the upstream `OverlayManager.Add*` methods (optional parameters mirror upstream's, by design), and `Rect`/`Point`/`Size` ↔ `System.Drawing` conversions. Panel/façade controls (ImagePanel and the like) deliberately live in CDS.OpenCvSharpPlayground, not here.

**Strides** need no handling here. `SetImage` wraps the `Mat` in a `MatImageSource` reporting `Mat.Step()` as the stride; since `CDS.ImageDisplay.WinForms` 3.7.1, `BitmapDisplayPanel` copies row by row when that differs from its bitmap's, so unpadded strides and sub-Mat ROIs cost a single copy.

**`ImageViewer`** is a thin modal `Form` containing a `BitmapDisplayPanel` that calls `SetImage` on load.

### Demo forms

| Form | What it covers |
|---|---|
| `FormShowMatDemo` | `Mat.Show()` — all pixel formats, aligned + unaligned strides, sub-mat ROI |
| `FormSetImageDemo` | `BitmapDisplayPanel.SetImage()` — GaussianBlur pipeline, multi-panel sync |

`FormTestLauncher` is the top-level menu that opens the demo forms.

## Key Dependencies

Versions are set centrally in `Directory.Packages.props`; `PackageReference` items carry no `Version`. `nuget.config` restricts restore to nuget.org.

| Package | Role |
|---|---|
| `CDS.ImageDisplay.WinForms` | Provides `BitmapDisplayPanel` and `IImageSource` |
| `OpenCvSharp4` | OpenCV bindings |
| `OpenCvSharp4.runtime.win` / `.win-arm64` | Native runtimes (Demo and Tests) |
| `CDS.WinFormsMenus` | Tree-menu UI in the demo launcher |
| `MinVer` | Derives assembly/package version from git tags |

## Versioning & Releasing

Version is derived automatically by MinVer from git tags. Tags **must** use a lowercase `v` prefix. Releases up to `V1.2.0` kept their uppercase tags, which MinVer still reads; don't rewrite them.

```powershell
git tag -a v1.2.1 -m "Release 1.2.1"
git push origin v1.2.1
```

Pushing a `v*.*.*` tag triggers `.github/workflows/release.yml`, which builds, packs, creates a GitHub Release, and pushes to NuGet.org.

The package publishes through a nuget.org Trusted Publisher for this repo/workflow. No API key secret is needed.
