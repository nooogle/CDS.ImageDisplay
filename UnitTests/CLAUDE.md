# CLAUDE.md

- MSTest with AwesomeAssertions, not FluentAssertions. Names take the form `Method_Scenario_Expected`.
- Tests run one at a time (`DoNotParallelize` in `MSTestSettings.cs`), because they share process-wide WinForms and GDI+
  state. Keep it that way, and still don't let a test change process-wide state, such as
  `WindowsFormsSynchronizationContext.AutoInstall`.
- Test anything that posts to the UI thread through `UIThreadHarness` with a `QueuedSynchronizationContext`, which lets the
  test choose when posted work runs. Don't use sleeps or `Application.DoEvents`, which may never return while another
  thread keeps posting.
- `OverlayManager` drawing tests are the exception: `DrawingToolsPool` checks for a real
  `WindowsFormsSynchronizationContext`, so run them on an STA thread without the queued context.
- `UITests/` is a FlaUI rig with no tests in it yet, hence its `--ignore-exit-code 8`. CI runs `UnitTests` only.
