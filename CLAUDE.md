# CLAUDE.md

A WinForms library (`net10.0-windows` and `net48`) for displaying, zooming, panning and annotating images, published
to NuGet. `docs/` covers each feature; the XML docs cover the design of each class.

## Commands

These need Windows.

```bash
dotnet build
dotnet test --project UnitTests/UnitTests.csproj
dotnet test --project UnitTests/UnitTests.csproj --filter "FullyQualifiedName~VirtualDisplay"
dotnet run --project BenchmarkTests -c Release
```

The solution deliberately leaves `BenchmarkTests` out of Debug builds, and the test projects out of Release builds.

## Rules

- Commercial apps depend on this library. Don't break its public API or behaviour without asking.
- Zoom and pan maths belongs in `VirtualDisplay`, which has no GDI+ drawing in it.
- Three coordinate spaces are in use: image, display and paint-rect (see `docs/display.md`). Be explicit about which one
  a `PointF` or `RectangleF` is in.
- From another thread, get to the UI thread with `UIDispatcher`, not `InvokeRequired` and `BeginInvoke`, which go wrong when
  the control has no handle.
- Get pens, brushes and fonts from `DrawingToolsPool` in paint code, on the UI thread only.
- `FormStatePersister` restores in `EndInit`, never from `Load`: by then, setting `WindowState` shows the form too early.
- Lay out controls and forms in standard `.Designer.cs` files, so they stay editable in the Visual Studio designer.
- British English in comments, docs and UI text. XML docs on all public members.
