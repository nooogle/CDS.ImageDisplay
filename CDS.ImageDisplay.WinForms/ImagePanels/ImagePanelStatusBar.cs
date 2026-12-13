using System;
using System.Collections.Generic;
using System.Text;

namespace CDS.ImageDisplay.WinForms.ImagePanels;

/// <summary>
/// The strip along the bottom of an <see cref="ImagePanel"/>: the displayed image's size and
/// format, the pointer position in image coordinates and the pixel value under it, plus any fields
/// the host adds. Access via <see cref="ImagePanel.StatusBar"/>.
/// </summary>
/// <remarks>
/// <para>
/// The panel fills in the image format, position and value itself. Everything else is a named
/// field the host supplies — <c>SetField("ROI", "x=10 y=20 w=100 h=50")</c> — rendered after the
/// built-ins in the order the names were first used.
/// </para>
/// <para>
/// Safe to call from any thread; the panel posts its own repaint.
/// </para>
/// </remarks>
public sealed class ImagePanelStatusBar
{
    private const string FieldSeparator = "    ";

    private readonly object _gate = new();
    private readonly List<(string Name, string Text)> _hostFields = [];
    private readonly Action _onChanged;

    private volatile bool _visible = true;
    private string _imageFormat = string.Empty;
    private string _position = string.Empty;
    private string _value = string.Empty;

    internal ImagePanelStatusBar(Action onChanged) => _onChanged = onChanged;

    /// <summary>
    /// Whether the strip is shown. Defaults to <see langword="true"/>.
    /// </summary>
    /// <remarks>
    /// Switching it off is not only cosmetic: the panel then does no work on mouse movement, and
    /// releases the copy of the image that pixel values are read from. Switching it back on gives
    /// coordinates immediately, but pixel values only from the next image the panel is given.
    /// </remarks>
    public bool Visible
    {
        get => _visible;
        set
        {
            if (_visible == value)
            {
                return;
            }

            _visible = value;
            _onChanged();
        }
    }

    /// <summary>
    /// Adds or replaces one of the host's own fields.
    /// </summary>
    /// <param name="name">
    /// The field's name, which is also its label — <c>SetField("ROI", …)</c> renders as
    /// <c>ROI: …</c>. Fields appear in the order their names were first used.
    /// </param>
    /// <param name="text">The text to show, or <see langword="null"/> to remove the field.</param>
    /// <exception cref="ArgumentException"><paramref name="name"/> is null or blank.</exception>
    public void SetField(string name, string? text)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("A field needs a name.", nameof(name));
        }

        lock (_gate)
        {
            var index = _hostFields.FindIndex(field => string.Equals(field.Name, name, StringComparison.Ordinal));

            if (text is null)
            {
                if (index < 0)
                {
                    return;
                }

                _hostFields.RemoveAt(index);
            }
            else if (index < 0)
            {
                _hostFields.Add((name, text));
            }
            else
            {
                _hostFields[index] = (name, text);
            }
        }

        _onChanged();
    }

    /// <summary>
    /// Removes every field the host added. The panel's own fields are not affected.
    /// </summary>
    public void Clear()
    {
        lock (_gate)
        {
            if (_hostFields.Count == 0)
            {
                return;
            }

            _hostFields.Clear();
        }

        _onChanged();
    }

    internal void SetImageFormat(string imageFormat)
    {
        lock (_gate)
        {
            if (_imageFormat == imageFormat)
            {
                return;
            }

            _imageFormat = imageFormat;
        }

        _onChanged();
    }

    internal void SetPositionAndValue(string position, string value)
    {
        lock (_gate)
        {
            if (_position == position && _value == value)
            {
                return;
            }

            _position = position;
            _value = value;
        }

        _onChanged();
    }

    internal string Render()
    {
        var builder = new StringBuilder();

        lock (_gate)
        {
            // First, because it changes only with the image: fields after the position shift as
            // the pointer moves, and one that jumped about with them would be hard to read.
            Append(builder, _imageFormat);
            Append(builder, _position);
            Append(builder, _value);

            foreach (var (name, text) in _hostFields)
            {
                Append(builder, $"{name}: {text}");
            }
        }

        return builder.ToString();
    }

    private static void Append(StringBuilder builder, string text)
    {
        if (text.Length == 0)
        {
            return;
        }

        if (builder.Length > 0)
        {
            builder.Append(FieldSeparator);
        }

        builder.Append(text);
    }
}
