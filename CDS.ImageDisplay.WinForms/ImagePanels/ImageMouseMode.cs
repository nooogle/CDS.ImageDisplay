namespace CDS.ImageDisplay.WinForms.ImagePanels;

/// <summary>
/// What the left mouse button does on an <see cref="ImagePanel"/>. Set via
/// <see cref="ImagePanel.MouseMode"/>.
/// </summary>
/// <remarks>
/// <para>
/// Exactly one selection tool is attached to the display at a time. The underlying managers each
/// hook the display's mouse events with no knowledge of one another, so two attached at once would
/// both respond to the same drag.
/// </para>
/// <para>
/// Panning and zooming are only suspended for the duration of a drag the active tool has claimed,
/// so the mouse wheel still zooms in every mode, and <b>holding the spacebar always forces a plain
/// pan drag</b> whatever the mode.
/// </para>
/// </remarks>
public enum ImageMouseMode
{
    /// <summary>
    /// No selection tool. The left button pans. This is the default.
    /// </summary>
    None = 0,

    /// <summary>
    /// The left button draws, moves and resizes a single rectangular region of interest, reachable
    /// as <see cref="ImagePanel.SingleRoi"/>. Arrow keys nudge it and Shift+arrows resize it, once
    /// the image has keyboard focus.
    /// </summary>
    SingleRoi,

    /// <summary>
    /// The left button draws, moves and re-ends a single line, reachable as
    /// <see cref="ImagePanel.Line"/>.
    /// </summary>
    Line,

    /// <summary>
    /// The panel supplies no tool of its own, and instead suppresses the built-in pan for the
    /// duration of any left drag so the host owns it. Handle <see cref="ImagePanel.ImageMouseDown"/>,
    /// <see cref="ImagePanel.ImageMouseMove"/> and <see cref="ImagePanel.ImageMouseUp"/>, which carry
    /// the pointer already mapped into image coordinates, and draw through
    /// <see cref="ImagePanel.Overlays"/>.
    /// </summary>
    Custom,
}
