using System.ComponentModel;
using System.Text.RegularExpressions;

namespace CDS.ImageDisplay.WinForms.ImageBrowsing;

/// <summary>
/// A panel that displays a folder's image files as a thumbnail list.
/// </summary>
/// <remarks>
/// <para>
/// Uses <see cref="ListView"/> virtual mode so the control stays responsive with folders of
/// any size — including network or cloud-backed paths such as Dropbox. Only the file names are
/// enumerated up front; pixel data is never touched until an item scrolls into view.
/// </para>
/// <para>
/// Thumbnail loading is debounced: loading begins only after scrolling has been idle for
/// <see cref="DebounceDelayMs"/> milliseconds, so rapidly-scrolled items generate no I/O.
/// Loaded thumbnails are kept in a bounded LRU cache of up to <see cref="MaxCachedThumbnails"/>
/// entries. When the cache is full the least-recently-viewed thumbnail is evicted and its
/// slot is reused.
/// </para>
/// </remarks>
public partial class ImageListPanel : UserControl
{
    /// <summary>Default file provider that enumerates and filters files in the current folder.</summary>
    private static readonly Func<string, Regex, IEnumerable<string>> s_defaultFileProvider = GetDefaultFiles;

    /// <summary>Default thumbnail edge length in logical (96 dpi) pixels.</summary>
    private const int DefaultThumbnailHeight = 48;

    /// <summary>Largest image edge an <see cref="ImageList"/> accepts.</summary>
    private const int MaxImageListSize = 256;

    /// <summary>Vertical padding the list adds around each thumbnail, in logical pixels.</summary>
    private const int RowPadding = 6;

    /// <summary>Default regex pattern — matches common image file extensions.</summary>
    private const string DefaultRegexPattern = @"(?i)\.(png|jpg|jpeg|bmp|gif|tif|tiff)$";

    /// <summary>Maximum number of decoded thumbnails kept in the LRU cache.</summary>
    public const int MaxCachedThumbnails = 400;

    /// <summary>Scroll-idle time in milliseconds before thumbnail loading begins.</summary>
    public const int DebounceDelayMs = 150;

    /// <summary>Number of items loaded beyond each edge of the visible range to pre-populate the cache for keyboard navigation.</summary>
    public const int PreloadOverrun = 5;

    // -----------------------------------------------------------------------
    // File list
    // -----------------------------------------------------------------------

    private readonly List<string> _files = [];
    private Func<string, Regex, IEnumerable<string>> _fileProvider = s_defaultFileProvider;
    private string _folder = string.Empty;
    private string _regexFilter = DefaultRegexPattern;

    // -----------------------------------------------------------------------
    // LRU thumbnail cache — maps file path to an ImageList slot index.
    //
    // Slot 0 is the placeholder.  Slots 1..N are allocated on demand up to
    // MaxCachedThumbnails, then reused in LRU order.
    // -----------------------------------------------------------------------

    private readonly Dictionary<string, int> _thumbnailSlots = [];
    private readonly LinkedList<string> _lruOrder = new();
    private readonly Dictionary<string, LinkedListNode<string>> _lruNodes = [];
    private int _nextSlot = 1;
    private Bitmap? _placeholder;

    // -----------------------------------------------------------------------
    // Status indicator
    // -----------------------------------------------------------------------

    private Func<string, ImageItemStatus?>? _statusProvider;

    // -----------------------------------------------------------------------
    // Scroll / load state
    // -----------------------------------------------------------------------

    private CancellationTokenSource? _cts;
    private int _pendingStart;
    private int _pendingEnd;
    private bool _pendingInitialRefresh;
    private int _thumbnailHeight = DefaultThumbnailHeight;

    // The range currently being loaded by LoadRangeAsync, or -1/-1 when nothing is in flight.
    // Distinguishes a genuine new scroll from a CacheVirtualItems hint that RedrawItems triggered
    // for an item this same load is about to reach — see OnListViewCacheVirtualItems.
    private int _loadingStart = -1;
    private int _loadingEnd = -1;
    private int _loadGeneration;

    // -----------------------------------------------------------------------
    // Events
    // -----------------------------------------------------------------------

    /// <summary>Raised when the user selects a different item in the list.</summary>
    public event EventHandler<ImageFileEventArgs>? SelectionChanged;

    /// <summary>Raised when the user activates an item (double-click or Enter).</summary>
    public event EventHandler<ImageFileEventArgs>? ItemDoubleClicked;

    // -----------------------------------------------------------------------
    // Properties
    // -----------------------------------------------------------------------

    /// <summary>
    /// Gets or sets the regular expression used to filter files in the folder.
    /// Defaults to common image extensions (PNG, JPG, BMP, GIF, TIFF).
    /// Changing this property re-populates the list.
    /// </summary>
    [DefaultValue(DefaultRegexPattern)]
    public string RegexFilter
    {
        get => _regexFilter;
        set
        {
            if (_regexFilter == value) { return; }

            _regexFilter = value;
            RefreshList();
        }
    }

    /// <summary>
    /// Gets or sets the delegate used to supply file paths for the current folder.
    /// The delegate receives the current folder and compiled regex filter.
    /// By default, files are enumerated from the current folder only and sorted by path.
    /// Changing this property re-populates the list.
    /// </summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Func<string, Regex, IEnumerable<string>> FileProvider
    {
        get => _fileProvider;
        set
        {
            if (value is null) { throw new ArgumentNullException(nameof(value)); }

            if (ReferenceEquals(_fileProvider, value)) { return; }

            _fileProvider = value;
            RefreshList();
        }
    }

    /// <summary>
    /// Gets or sets an optional delegate that provides per-item status information for display.
    /// The delegate receives a file path and returns an <see cref="ImageItemStatus"/>, or
    /// <see langword="null"/> if no indicator should be shown for that item.
    /// When <see langword="null"/> (the default), no status indicators are shown and the
    /// control's appearance and behaviour are identical to one without status support.
    /// Setting this property repaints the currently visible items.
    /// </summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Func<string, ImageItemStatus?>? StatusProvider
    {
        get => _statusProvider;
        set
        {
            if (ReferenceEquals(_statusProvider, value)) { return; }

            _statusProvider = value;
            RefreshStatuses();
        }
    }

    /// <summary>
    /// Gets or sets the height (and width) of each thumbnail in logical pixels — pixels at 100%
    /// display scaling (96 dpi). Thumbnails are drawn at the control's current DPI, so 48 is 96
    /// physical pixels at 200%, capped at 256 by <see cref="ImageList"/>.
    /// Minimum 16. Defaults to 48. Changing this property flushes the cache and re-populates the list.
    /// </summary>
    [DefaultValue(DefaultThumbnailHeight)]
    public int ThumbnailHeight
    {
        get => _thumbnailHeight;
        set
        {
            int clamped = Math.Max(16, value);
            if (_thumbnailHeight == clamped) { return; }

            _thumbnailHeight = clamped;
            ApplyImageListSize();
            RefreshList();
        }
    }

    /// <summary>
    /// Gets the full path of the currently selected file,
    /// or <see langword="null"/> if nothing is selected.
    /// </summary>
    [Browsable(false)]
    public string? SelectedFilePath
    {
        get
        {
            if (_listView.SelectedIndices.Count == 0) { return null; }

            int index = _listView.SelectedIndices[0];
            return index < _files.Count ? _files[index] : null;
        }
    }

    // -----------------------------------------------------------------------
    // Constructor
    // -----------------------------------------------------------------------

    /// <summary>Initialises a new instance of <see cref="ImageListPanel"/>.</summary>
    public ImageListPanel()
    {
        InitializeComponent();
        ApplyImageListSize();
        _debounceTimer.Interval = DebounceDelayMs;
        _listView.Columns.Add("Filename");
    }

    /// <summary>
    /// Applies any deferred virtual-list refresh once the control handle exists.
    /// </summary>
    /// <param name="e">The event data.</param>
    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);

        // Before a handle exists DeviceDpi is the system DPI. Under per-monitor awareness creating
        // the handle reads the window's real DPI without raising OnDpiChangedAfterParent.
        ApplyDpiIfChanged();

        if (_pendingInitialRefresh)
        {
            QueueInitialRefresh();
        }
    }

    /// <summary>
    /// Redraws the thumbnails at the new DPI when the control moves to a monitor with different
    /// scaling, keeping the file list, selection and scroll position.
    /// </summary>
    /// <param name="e">The event data.</param>
    protected override void OnDpiChangedAfterParent(EventArgs e)
    {
        base.OnDpiChangedAfterParent(e);
        ApplyDpiIfChanged();
    }

    // -----------------------------------------------------------------------
    // DPI scaling
    // -----------------------------------------------------------------------

    /// <summary>The thumbnail edge length in physical pixels at the control's current DPI.</summary>
    private int DeviceThumbnailSize => ScaleThumbnailSize(_thumbnailHeight, DeviceDpi);

    /// <summary>The estimated height of one list row in physical pixels at the control's current DPI.</summary>
    private int DeviceRowHeight => Math.Max(1, DeviceThumbnailSize + ScaleToDpi(RowPadding, DeviceDpi));

    /// <summary>
    /// Converts a thumbnail size in logical pixels to physical pixels at <paramref name="dpi"/>,
    /// capped at the largest size an <see cref="ImageList"/> accepts.
    /// </summary>
    internal static int ScaleThumbnailSize(int logicalSize, int dpi) =>
        Math.Min(MaxImageListSize, ScaleToDpi(logicalSize, dpi));

    private static int ScaleToDpi(int logicalValue, int dpi) =>
        (int)Math.Round(logicalValue * (dpi / 96.0));

    /// <summary>
    /// Resizes the image list and regenerates the thumbnails if the control's DPI no longer matches
    /// the size they were made at.
    /// </summary>
    private void ApplyDpiIfChanged()
    {
        if (_imageList.ImageSize.Width == DeviceThumbnailSize) { return; }

        ApplyImageListSize();
        ResetCacheState();

        if (_files.Count == 0) { return; }

        if (_listView.IsHandleCreated)
        {
            _listView.Invalidate();
            ScheduleVisibleLoad();
        }
        else
        {
            _pendingInitialRefresh = true;
        }
    }

    /// <summary>
    /// Sizes the image list for the current DPI. This discards every image it holds, so the cache
    /// must be reset afterwards.
    /// </summary>
    private void ApplyImageListSize()
    {
        int size = DeviceThumbnailSize;
        _imageList.ImageSize = new Size(size, size);
    }

    // -----------------------------------------------------------------------
    // Public API
    // -----------------------------------------------------------------------

    /// <summary>
    /// Sets the folder whose image files are displayed and re-populates the list.
    /// </summary>
    /// <param name="folder">Full path to the folder to display.</param>
    public void SetFolder(string folder)
    {
        if (folder == null) { throw new ArgumentNullException(nameof(folder)); }
        _folder = folder;
        RefreshList();
    }

    /// <summary>Returns the full file paths of all items currently shown in the list.</summary>
    public IReadOnlyList<string> GetAllFilePaths() => _files.AsReadOnly();

    /// <summary>
    /// Selects the item at the given zero-based index and scrolls it into view.
    /// Does nothing if <paramref name="index"/> is out of range.
    /// </summary>
    public void SelectItemAt(int index)
    {
        if (index < 0 || index >= _files.Count) { return; }

        _listView.SelectedIndices.Clear();
        _listView.SelectedIndices.Add(index);
        _listView.EnsureVisible(index);
    }

    /// <summary>
    /// Selects the item immediately after the currently selected item.
    /// If nothing is selected, selects the first item.
    /// Does nothing if the list is empty or the last item is already selected.
    /// </summary>
    public void MoveToNext()
    {
        if (_files.Count == 0) { return; }

        int current = _listView.SelectedIndices.Count > 0 ? _listView.SelectedIndices[0] : -1;
        int next = current + 1;
        if (next >= _files.Count) { return; }

        _listView.SelectedIndices.Clear();
        _listView.SelectedIndices.Add(next);
        _listView.EnsureVisible(next);
    }

    /// <summary>
    /// Selects the item immediately before the currently selected item.
    /// Does nothing if the list is empty, nothing is selected, or the first item is already selected.
    /// </summary>
    public void MoveToPrevious()
    {
        if (_files.Count == 0 || _listView.SelectedIndices.Count == 0) { return; }

        int current = _listView.SelectedIndices[0];
        int prev = current - 1;
        if (prev < 0) { return; }

        _listView.SelectedIndices.Clear();
        _listView.SelectedIndices.Add(prev);
        _listView.EnsureVisible(prev);
    }

    /// <summary>
    /// Repaints the currently visible items to reflect any changes in the values returned by
    /// <see cref="StatusProvider"/>, without rebuilding the file list or flushing the thumbnail cache.
    /// </summary>
    /// <remarks>
    /// Call this when statuses change and the list should immediately show the updated indicators.
    /// Has no effect when the control has no window handle or the list is empty.
    /// </remarks>
    public void RefreshStatuses()
    {
        if (_files.Count == 0 || !IsHandleCreated || !_listView.IsHandleCreated) { return; }

        int topIndex = _listView.TopItem?.Index ?? 0;
        int rowHeight = DeviceRowHeight;
        int visibleCount = _listView.ClientSize.Height / rowHeight + 2;
        int endIndex = Math.Min(_files.Count - 1, topIndex + visibleCount - 1);

        if (topIndex <= endIndex)
        {
            _listView.RedrawItems(topIndex, endIndex, true);
        }
    }

    // -----------------------------------------------------------------------
    // List management
    // -----------------------------------------------------------------------

    private void RefreshList()
    {
        ResetCacheState();

        // Scroll back to the top while the old items still exist. Shrinking a virtual list that is
        // scrolled far down leaves the native control showing an out-of-range viewport (blank rows,
        // TopItem null) which a later EnsureVisible(0) does not repair.
        if (_listView.IsHandleCreated && _listView.VirtualListSize > 0)
        {
            _listView.EnsureVisible(0);
        }

        _files.Clear();
        _listView.VirtualListSize = 0;

        if (!Directory.Exists(_folder)) { return; }

        try
        {
            var regex = new Regex(_regexFilter);
            _files.AddRange(_fileProvider(_folder, regex) ?? []);
        }
        catch (Exception)
        {
            // Invalid regex or inaccessible folder — show nothing.
            return;
        }

        _listView.VirtualListSize = _files.Count;
        QueueInitialRefresh();
    }

    /// <summary>
    /// Queues a deferred refresh so the virtual list repaints after layout and handle creation complete.
    /// </summary>
    private void QueueInitialRefresh()
    {
        if (_files.Count == 0)
        {
            _pendingInitialRefresh = false;
            return;
        }

        if (!IsHandleCreated || !_listView.IsHandleCreated)
        {
            _pendingInitialRefresh = true;
            return;
        }

        _pendingInitialRefresh = false;
        BeginInvoke(RefreshInitialViewport);
    }

    /// <summary>
    /// Forces the first viewport of the virtual list to be realized and schedules thumbnail loading for it.
    /// </summary>
    private void RefreshInitialViewport()
    {
        if (IsDisposed || !IsHandleCreated || !_listView.IsHandleCreated || _files.Count == 0)
        {
            return;
        }

        _listView.EnsureVisible(0);
        _listView.Refresh();
        ScheduleVisibleLoad();
    }

    private void ScheduleVisibleLoad()
    {
        if (_files.Count == 0) { return; }

        int topIndex = _listView.TopItem?.Index ?? 0;
        int rowHeight = DeviceRowHeight;
        int visibleCount = _listView.ClientSize.Height / rowHeight + 2;

        _pendingStart = topIndex;
        _pendingEnd = Math.Min(_files.Count - 1, topIndex + visibleCount - 1);
        _debounceTimer.Start();
    }

    private void ResetCacheState()
    {
        _cts?.Cancel();
        _cts?.Dispose();
        _cts = null;
        _debounceTimer.Stop();
        _loadingStart = -1;
        _loadingEnd = -1;

        _thumbnailSlots.Clear();
        _lruOrder.Clear();
        _lruNodes.Clear();
        _nextSlot = 1;

        _imageList.Images.Clear();
        _placeholder?.Dispose();
        _placeholder = CreatePlaceholder();
        _imageList.Images.Add(_placeholder); // slot 0 — permanent placeholder
    }

    // -----------------------------------------------------------------------
    // LRU cache management
    // -----------------------------------------------------------------------

    /// <summary>
    /// Allocates an ImageList slot for a new thumbnail, evicting the LRU entry if at capacity.
    /// </summary>
    private int AllocateOrEvictSlot()
    {
        if (_nextSlot <= MaxCachedThumbnails)
        {
            _imageList.Images.Add(_placeholder!); // grow the list by one slot
            return _nextSlot++;
        }

        // Evict the least-recently-used entry and reuse its slot.
        string lruPath = _lruOrder.Last!.Value;
        int slot = _thumbnailSlots[lruPath];

        _thumbnailSlots.Remove(lruPath);
        _lruNodes.Remove(lruPath);
        _lruOrder.RemoveLast();

        _imageList.Images[slot] = _placeholder!; // reset so the evicted row shows a placeholder
        return slot;
    }

    private void AssignThumbnail(string filePath, Bitmap thumb)
    {
        int slot;

        if (_thumbnailSlots.TryGetValue(filePath, out int existingSlot))
        {
            slot = existingSlot;
            TouchLru(filePath);
        }
        else
        {
            slot = AllocateOrEvictSlot();
            _thumbnailSlots[filePath] = slot;
            _lruNodes[filePath] = _lruOrder.AddFirst(filePath);
        }

        _imageList.Images[slot] = thumb; // ImageList copies the pixels internally
    }

    private void TouchLru(string filePath)
    {
        if (!_lruNodes.TryGetValue(filePath, out var node)) { return; }

        _lruOrder.Remove(node);
        _lruOrder.AddFirst(node);
    }

    // -----------------------------------------------------------------------
    // Async thumbnail loading
    // -----------------------------------------------------------------------

    private void ScheduleLoad(int startIndex, int endIndex)
    {
        _cts?.Cancel();
        _cts?.Dispose();
        _cts = new CancellationTokenSource();
        _loadingStart = startIndex;
        _loadingEnd = endIndex;
        _ = LoadRangeAsync(startIndex, endIndex, ++_loadGeneration, _cts.Token);
    }

    private async Task LoadRangeAsync(int startIndex, int endIndex, int generation, CancellationToken token)
    {
        try
        {
            for (int i = startIndex; i <= endIndex; i++)
            {
                if (token.IsCancellationRequested) { return; }

                string file = _files[i];
                if (_thumbnailSlots.ContainsKey(file)) { continue; } // already cached

                Bitmap? thumb = null;
                try
                {
                    int size = DeviceThumbnailSize;
                    thumb = await Task.Run(() => LoadThumbnail(file, size), token).ConfigureAwait(true);
                }
                catch (OperationCanceledException)
                {
                    return;
                }
                catch (Exception)
                {
                    continue; // unreadable file — leave as placeholder
                }

                if (token.IsCancellationRequested)
                {
                    thumb?.Dispose();
                    return;
                }

                AssignThumbnail(file, thumb);
                thumb.Dispose(); // ImageList copied the pixels; the managed wrapper is no longer needed
                _listView.RedrawItems(i, i, true);
            }
        }
        finally
        {
            // RedrawItems() on an owner-data ListView re-issues a CacheVirtualItems hint for
            // whatever it just redrew — see OnListViewCacheVirtualItems, which needs this range to
            // recognise that echo instead of mistaking it for a new scroll. Once nothing is in
            // flight (whether this pass finished, was cancelled, or was superseded), clear it so a
            // genuine subsequent scroll is never suppressed. Ownership is by generation, not range:
            // a cancelled pass must not clear the markers of a replacement over the same range.
            if (generation == _loadGeneration)
            {
                _loadingStart = -1;
                _loadingEnd = -1;
            }
        }
    }

    private static Bitmap LoadThumbnail(string filePath, int size)
    {
        using var original = new Bitmap(filePath);
        var thumb = new Bitmap(size, size);
        using var g = Graphics.FromImage(thumb);
        g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
        g.Clear(Color.Transparent);

        float scale = Math.Min((float)size / original.Width, (float)size / original.Height);
        int w = (int)(original.Width * scale);
        int h = (int)(original.Height * scale);
        int x = (size - w) / 2;
        int y = (size - h) / 2;
        g.DrawImage(original, x, y, w, h);

        return thumb;
    }

    private Bitmap CreatePlaceholder()
    {
        int size = DeviceThumbnailSize;
        var bmp = new Bitmap(size, size);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.LightGray);
        return bmp;
    }

    /// <summary>
    /// Returns the default file sequence for the control by enumerating the current folder only.
    /// </summary>
    /// <param name="folder">The folder to search.</param>
    /// <param name="regex">The compiled file-name filter.</param>
    /// <returns>The matching file paths in ascending ordinal-ignore-case order.</returns>
    private static IEnumerable<string> GetDefaultFiles(string folder, Regex regex)
    {
        return Directory.EnumerateFiles(folder)
            .Where(filePath => (File.GetAttributes(filePath) & FileAttributes.Hidden) == 0)
            .Where(filePath => regex.IsMatch(filePath))
            .OrderBy(filePath => filePath, StringComparer.OrdinalIgnoreCase);
    }

    // -----------------------------------------------------------------------
    // ListView event handlers
    // -----------------------------------------------------------------------

    private void OnListViewRetrieveVirtualItem(object? sender, RetrieveVirtualItemEventArgs e)
    {
        string file = _files[e.ItemIndex];

        int imageIndex = 0;
        if (_thumbnailSlots.TryGetValue(file, out int slot))
        {
            imageIndex = slot;
            TouchLru(file); // protect recently-viewed items from eviction
        }

        string displayName = Path.GetFileName(file);
        var item = new ListViewItem(displayName)
        {
            Tag = file,
            ImageIndex = imageIndex,
        };

        if (_statusProvider is not null)
        {
            var status = _statusProvider(file);
            if (status is not null)
            {
                item.BackColor = status.Color;
                if (!string.IsNullOrEmpty(status.BadgeText))
                {
                    item.Text = $"[{status.BadgeText}] {displayName}";
                }
            }
        }

        e.Item = item;
    }

    private void OnListViewCacheVirtualItems(object? sender, CacheVirtualItemsEventArgs e)
    {
        // Called during scrolling with the index range the ListView is about to render — but also,
        // for an owner-data ListView, as an echo of our own RedrawItems(i, i, true) call once an
        // item finishes loading, reporting a hint for just that item. Ignore hints entirely inside
        // the range LoadRangeAsync is already working through: treating that echo as a new scroll
        // would restart the debounce and — once decoding takes longer than DebounceDelayMs per
        // item, e.g. large source images — cancel and reschedule the load on that stale one-item
        // range before the wider range it belongs to ever finishes, silently dropping the rest.
        if (_loadingStart >= 0 && e.StartIndex >= _loadingStart && e.EndIndex <= _loadingEnd)
        {
            return;
        }

        // A genuine scroll. Merge with, rather than overwrite, whatever's already pending if its
        // debounce hasn't fired yet — some scrolls are reported as more than one hint for the same
        // settled viewport, and overwriting would silently drop whichever part arrived first.
        _pendingStart = _debounceTimer.Enabled ? Math.Min(_pendingStart, e.StartIndex) : e.StartIndex;
        _pendingEnd = _debounceTimer.Enabled ? Math.Max(_pendingEnd, e.EndIndex) : e.EndIndex;
        _debounceTimer.Stop();
        _debounceTimer.Start();
    }

    private void OnListViewThumbDragStarted(object? sender, EventArgs e)
    {
        // Don't compete with the drag: stop anything in flight and hold off until release.
        _debounceTimer.Stop();
        _cts?.Cancel();
        _loadingStart = -1;
        _loadingEnd = -1;
    }

    private void OnListViewScrollEnded(object? sender, EventArgs e) => ScheduleVisibleLoad();

    private void OnDebounceTimerTick(object? sender, EventArgs e)
    {
        _debounceTimer.Stop();
        if (_listView.IsThumbDragging) { return; } // loading starts when the thumb is released

        int start = Math.Max(0, _pendingStart - PreloadOverrun);
        int end = Math.Min(_files.Count - 1, _pendingEnd + PreloadOverrun);
        ScheduleLoad(start, end);
    }

    private void OnListViewSelectedIndexChanged(object? sender, EventArgs e)
    {
        var path = SelectedFilePath;
        if (path is not null)
        {
            SelectionChanged?.Invoke(this, new ImageFileEventArgs(path));
        }
    }

    private void OnListViewItemActivate(object? sender, EventArgs e)
    {
        var path = SelectedFilePath;
        if (path is not null)
        {
            ItemDoubleClicked?.Invoke(this, new ImageFileEventArgs(path));
        }
    }

    private void OnListViewSizeChanged(object? sender, EventArgs e)
    {
        if (_listView.Columns.Count > 0)
        {
            _listView.Columns[0].Width = _listView.ClientSize.Width;
        }
    }
}
