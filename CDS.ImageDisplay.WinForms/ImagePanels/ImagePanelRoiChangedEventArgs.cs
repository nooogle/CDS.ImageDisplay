using System;
using System.Drawing;

namespace CDS.ImageDisplay.WinForms.ImagePanels;

/// <summary>
/// Carries a region of interest the user is drawing, moving or resizing on an
/// <see cref="ImagePanel"/>.
/// </summary>
public sealed class ImagePanelRoiChangedEventArgs : EventArgs
{
    /// <summary>
    /// Initialises a new instance.
    /// </summary>
    /// <param name="rectangle">The region in image coordinates, or null if there is none.</param>
    public ImagePanelRoiChangedEventArgs(Rectangle? rectangle)
    {
        Rectangle = rectangle;
    }

    /// <summary>The region in image coordinates, or null if there is none.</summary>
    public Rectangle? Rectangle { get; }

    /// <summary>True when a region is set.</summary>
    public bool HasRoi => Rectangle is not null;
}
