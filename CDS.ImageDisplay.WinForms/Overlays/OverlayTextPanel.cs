using CDS.ImageDisplay.WinForms.BitmapDisplay;

namespace CDS.ImageDisplay.WinForms.Overlays;

/// <summary>
/// A caption box drawn in the top-left corner of the display, for results, timings and other ad hoc
/// readouts. Access via <see cref="OverlayManager.TextPanel"/>. Drawn by a <see cref="TextPanelStd"/>,
/// so lines are styled by their <see cref="TextPanelStdMsgTypes"/>.
/// </summary>
/// <remarks>
/// Safe to call from any thread; the manager posts its own repaint. The exception is
/// <see cref="DrawingSpecs"/>, which is configuration: change it on the UI thread.
/// </remarks>
public sealed class OverlayTextPanel
{
    private readonly OverlayManager _owner;
    private readonly List<Message> _messages = [];
    private readonly TextPanelStd _panel = new();

    /// <summary>Guarded by the owner's gate. Set while an update is open, so paint sees the previous frame.</summary>
    private Message[]? _frozen;

    /// <summary>What <see cref="_panel"/> currently holds. UI thread only.</summary>
    private Message[] _drawn = [];

    internal OverlayTextPanel(OverlayManager owner) => _owner = owner;

    /// <summary>
    /// The styles for the background box and each message type. Change these on the UI thread.
    /// </summary>
    public TextPanelStdMsgDrawingSpecs DrawingSpecs => _panel.DrawingSpecs;

    /// <summary>
    /// Adds a line of text.
    /// </summary>
    /// <param name="text">The text to display.</param>
    /// <param name="type">The message type, which sets the style. Defaults to <see cref="TextPanelStdMsgTypes.Info"/>.</param>
    public void AddText(string text, TextPanelStdMsgTypes type = TextPanelStdMsgTypes.Info) => AddMessage(type, text);

    /// <summary>
    /// Adds a line of text of the given type.
    /// </summary>
    /// <param name="type">The message type, which sets the style.</param>
    /// <param name="text">The text to display.</param>
    public void AddMessage(TextPanelStdMsgTypes type, string text)
    {
        if (text is null) { throw new ArgumentNullException(nameof(text)); }

        Add(new Message(type, text, IsBlank: false));
    }

    /// <summary>
    /// Adds a line made of two fields, the first padded with spaces to a fixed width.
    /// </summary>
    /// <param name="type">The message type, which sets the style.</param>
    /// <param name="text1">The first field.</param>
    /// <param name="text1PaddedLength">The width the first field is padded to.</param>
    /// <param name="text2">The second field.</param>
    public void AddPaddedMessage(TextPanelStdMsgTypes type, string text1, int text1PaddedLength, string text2)
    {
        if (text1 is null) { throw new ArgumentNullException(nameof(text1)); }
        if (text2 is null) { throw new ArgumentNullException(nameof(text2)); }

        AddMessage(type, text1.PadRight(text1PaddedLength) + text2);
    }

    /// <summary>
    /// Adds a line made of three fields, the first two padded with spaces to fixed widths.
    /// </summary>
    /// <param name="type">The message type, which sets the style.</param>
    /// <param name="text1">The first field.</param>
    /// <param name="text1PaddedLength">The width the first field is padded to.</param>
    /// <param name="text2">The second field.</param>
    /// <param name="text2PaddedLength">The width the second field is padded to.</param>
    /// <param name="text3">The third field.</param>
    public void AddPaddedMessage(TextPanelStdMsgTypes type, string text1, int text1PaddedLength, string text2, int text2PaddedLength, string text3)
    {
        if (text1 is null) { throw new ArgumentNullException(nameof(text1)); }
        if (text2 is null) { throw new ArgumentNullException(nameof(text2)); }
        if (text3 is null) { throw new ArgumentNullException(nameof(text3)); }

        AddMessage(type, text1.PadRight(text1PaddedLength) + text2.PadRight(text2PaddedLength) + text3);
    }

    /// <summary>
    /// Adds a blank separator line.
    /// </summary>
    public void AddBlankLine() => Add(new Message(default, " ", IsBlank: true));

    /// <summary>
    /// Removes all lines.
    /// </summary>
    public void Clear()
    {
        lock (_owner.Gate) { _messages.Clear(); }
        _owner.NotifyChanged();
    }

    /// <summary>Called under the owner's gate when an update opens.</summary>
    internal void Freeze() => _frozen = [.. _messages];

    /// <summary>Called under the owner's gate when the last update closes.</summary>
    internal void Unfreeze() => _frozen = null;

    /// <summary>
    /// Draws the box and its lines. A no-op while there are no lines, or every line is blank.
    /// </summary>
    internal void Draw(BitmapDisplayPanel display, Graphics graphics)
    {
        Message[] messages;
        lock (_owner.Gate) { messages = _frozen ?? [.. _messages]; }

        if (Array.TrueForAll(messages, static message => message.IsBlank || string.IsNullOrWhiteSpace(message.Text)))
        {
            return;
        }

        if (!AreEqual(messages, _drawn))
        {
            _panel.Clear();

            foreach (Message message in messages)
            {
                if (message.IsBlank)
                {
                    _panel.AddBlankLine();
                }
                else
                {
                    _panel.AddMessage(message.Type, message.Text);
                }
            }

            _drawn = messages;
        }

        _panel.Draw(display, graphics);
    }

    private void Add(Message message)
    {
        lock (_owner.Gate) { _messages.Add(message); }
        _owner.NotifyChanged();
    }

    private static bool AreEqual(Message[] a, Message[] b)
    {
        if (a.Length != b.Length)
        {
            return false;
        }

        for (int i = 0; i < a.Length; i++)
        {
            if (!a[i].Equals(b[i]))
            {
                return false;
            }
        }

        return true;
    }

    private readonly record struct Message(TextPanelStdMsgTypes Type, string Text, bool IsBlank);
}
