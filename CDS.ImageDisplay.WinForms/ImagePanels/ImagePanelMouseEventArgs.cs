using System;
using System.Drawing;
using System.Windows.Forms;

namespace CDS.ImageDisplay.WinForms.ImagePanels;

/// <summary>
/// A mouse event on an <see cref="ImagePanel"/>'s image, with the pointer already mapped out of
/// display pixels and into image coordinates.
/// </summary>
/// <remarks>
/// Raised in every <see cref="ImageMouseMode"/>. Only <see cref="ImageMouseMode.Custom"/>
/// additionally suspends the built-in pan for the drag, which is what lets a handler own the left
/// button.
/// </remarks>
public sealed class ImagePanelMouseEventArgs : EventArgs
{
    internal ImagePanelMouseEventArgs(
        MouseButtons button,
        Point displayLocation,
        PointF imagePoint,
        bool isOverImage,
        bool panKeyHeld)
    {
        Button = button;
        DisplayLocation = displayLocation;
        ImagePoint = imagePoint;
        IsOverImage = isOverImage;
        PanKeyHeld = panKeyHeld;
    }

    /// <summary>The button involved, or <see cref="MouseButtons.None"/> for a plain move.</summary>
    public MouseButtons Button { get; }

    /// <summary>The pointer in the display control's own pixels.</summary>
    public Point DisplayLocation { get; }

    /// <summary>
    /// The pointer in image coordinates, to sub-pixel precision — one image pixel spans many
    /// display pixels when zoomed in, so the fraction is real information rather than noise.
    /// </summary>
    public PointF ImagePoint { get; }

    /// <summary>
    /// The image pixel under the pointer. Floored rather than rounded, because a pixel covers the
    /// half-open range [n, n+1) — rounding would name the neighbour for the outer half of every
    /// pixel.
    /// </summary>
    public Point ImagePixel => new((int)Math.Floor(ImagePoint.X), (int)Math.Floor(ImagePoint.Y));

    /// <summary>
    /// True when the pointer is over the image itself. The display area is larger than the image
    /// whenever the image does not fill it, so this is regularly false and
    /// <see cref="ImagePixel"/> is then outside the image bounds.
    /// </summary>
    public bool IsOverImage { get; }

    /// <summary>
    /// True while the spacebar is held, which forces a plain pan drag whatever the
    /// <see cref="ImageMouseMode"/> is.
    /// </summary>
    /// <remarks>
    /// An <see cref="ImageMouseMode.Custom"/> handler should ignore any event with this set: the
    /// panel has deliberately left the left button with the panner for this drag, so acting on it
    /// as well means the tool and the pan both run off one gesture.
    /// </remarks>
    public bool PanKeyHeld { get; }
}
