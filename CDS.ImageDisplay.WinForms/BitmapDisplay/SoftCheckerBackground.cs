using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace CDS.ImageDisplay.WinForms.BitmapDisplay;

/// <summary>
/// Draws the default background of a <see cref="BitmapDisplayPanel"/>: a pale grey checkerboard, with every
/// other square tinted rose, sand, mint or sky in turn.
/// </summary>
/// <remarks>
/// The colours are faint, and average out to almost grey, so that they don't affect how the image looks.
/// CDS.ImageDisplay.Avalonia has the same pattern; keep the two in step.
/// </remarks>
internal sealed class SoftCheckerBackground : IDisposable
{
    /// <summary>The width and height of the repeating tile, in squares.</summary>
    internal const int SquaresPerTile = 8;

    /// <summary>The width and height of a square at 96 dpi, in pixels.</summary>
    internal const int LogicalSquareSize = 8;

    private static readonly Color s_plain = Color.FromArgb(0xE6, 0xE7, 0xE9);

    private static readonly Color[] s_tints =
    [
        Color.FromArgb(0xE4, 0xDC, 0xE0),
        Color.FromArgb(0xE2, 0xE0, 0xDA),
        Color.FromArgb(0xD9, 0xE0, 0xDF),
        Color.FromArgb(0xD8, 0xDF, 0xE5),
    ];

    private TextureBrush? _brush;
    private int _squareSize;


    /// <summary>
    /// The colour of a square, counted from the top left.
    /// </summary>
    internal static Color GetSquareColour(int column, int row) =>
        (column + row) % 2 != 0 ? s_plain : s_tints[(((column + row) / 2) + row) % s_tints.Length];


    /// <summary>
    /// Fills <paramref name="area"/>, with the pattern starting at the graphics origin.
    /// </summary>
    internal void Paint(Graphics graphics, Rectangle area, int deviceDpi)
    {
        int squareSize = Math.Max(1, BitmapDisplayPanel.ScaleToDpi(LogicalSquareSize, deviceDpi));

        if (_brush is null || squareSize != _squareSize)
        {
            _brush?.Dispose();
            _brush = CreateBrush(squareSize);
            _squareSize = squareSize;
        }

        graphics.FillRectangle(_brush, area);
    }


    /// <inheritdoc/>
    public void Dispose()
    {
        _brush?.Dispose();
        _brush = null;
    }


    private static TextureBrush CreateBrush(int squareSize)
    {
        int tileSize = SquaresPerTile * squareSize;
        using var tile = new Bitmap(tileSize, tileSize);
        using var graphics = Graphics.FromImage(tile);

        for (int row = 0; row < SquaresPerTile; row++)
        {
            for (int column = 0; column < SquaresPerTile; column++)
            {
                using var brush = new SolidBrush(GetSquareColour(column, row));
                graphics.FillRectangle(brush, column * squareSize, row * squareSize, squareSize, squareSize);
            }
        }

        // The brush takes its own copy of the tile.
        return new TextureBrush(tile, WrapMode.Tile);
    }
}
