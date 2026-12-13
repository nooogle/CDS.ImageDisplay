using System;
using System.Drawing;

namespace CDS.ImageDisplay.WinForms.ImagePanels;

/// <summary>
/// Carries a line the user is drawing or repositioning on an <see cref="ImagePanel"/>.
/// </summary>
public sealed class ImagePanelLineChangedEventArgs : EventArgs
{
    /// <summary>
    /// Initialises a new instance.
    /// </summary>
    /// <param name="endpoints">The line's endpoints in image coordinates, or null if there is no line.</param>
    public ImagePanelLineChangedEventArgs((Point Start, Point End)? endpoints)
    {
        Endpoints = endpoints;
    }

    /// <summary>The line's endpoints in image coordinates, or null if there is no line.</summary>
    public (Point Start, Point End)? Endpoints { get; }

    /// <summary>True when a line is set.</summary>
    public bool HasLine => Endpoints is not null;
}
