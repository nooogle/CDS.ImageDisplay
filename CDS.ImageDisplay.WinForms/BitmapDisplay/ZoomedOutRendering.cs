namespace CDS.ImageDisplay.WinForms.BitmapDisplay;

/// <summary>
/// How <see cref="BitmapDisplayPanel"/> draws an image that is shown smaller than its native size.
/// At 1:1 and above the image is always drawn nearest-neighbour, so every image pixel stays a crisp block.
/// </summary>
public enum ZoomedOutRendering
{
    /// <summary>
    /// Always nearest-neighbour. The fastest option, but fine detail shimmers and shows moiré patterns.
    /// </summary>
    NearestNeighbour,

    /// <summary>
    /// Nearest-neighbour while the view or the image is changing; once nothing has changed for a short
    /// time, the visible area is rendered once with high-quality filtering and reused for later repaints.
    /// That render costs tens to hundreds of milliseconds for very large images. Live video, where frames
    /// keep arriving, stays nearest-neighbour.
    /// </summary>
    SmoothWhenIdle,
}
