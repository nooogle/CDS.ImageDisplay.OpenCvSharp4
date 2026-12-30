# CLAUDE.md

A WinForms library that shows OpenCvSharp `Mat` images on the `BitmapDisplayPanel` from `CDS.ImageDisplay.WinForms`.

## Commands

These need Windows.

```bash
dotnet build
dotnet test
dotnet run --project CDS.ImageDisplay.OpenCvSharp4.Demo
```

Warnings are errors in Release builds only. The tests check pixels, strides and the histogram controls. Use the demo to
check by eye how each image type looks.

## Rules

- Extension methods live in the `OpenCvSharp` namespace on purpose, so callers find them without another `using`.
- Don't add stride handling or an extra copy here: `BitmapDisplayPanel` copies row by row when strides differ.
- `OverlayManagerExtensions` stays a thin set of adapters, and its optional parameters mirror the upstream
  `OverlayManager` methods on purpose. Panel controls belong in CDS.OpenCvSharpPlayground, not here.
- Package versions go in `Directory.Packages.props` only.
- Release tags use a lowercase `v` (`v1.2.1`). Leave the old uppercase tags alone: MinVer still counts them.
- Lay out controls and forms in standard `.Designer.cs` files, so they stay editable in the Visual Studio designer.
- British English in comments, docs and UI text. XML docs on all public members.
