using System.Windows;
using System.Windows.Controls;
using IconMaker.Core;

namespace IconMaker;

public partial class SizeDialog : Window
{
    private readonly int _sourceWidth;
    private readonly int _sourceHeight;
    private readonly bool _resizeModes;
    private bool _syncingSize;

    public SizeDialog(UiStrings text, string title, int width, int height, bool resizeModes = false)
    {
        InitializeComponent();
        _sourceWidth = width;
        _sourceHeight = height;
        _resizeModes = resizeModes;
        Title = title;
        Caption.Text = title;
        WidthLabel.Text = text.SizeWidth;
        HeightLabel.Text = text.SizeHeight;
        OkButton.Content = text.SizeOk;
        CancelButton.Content = text.SizeCancel;
        WidthBox.Text = width.ToString();
        HeightBox.Text = height.ToString();
        ModeStretch.Content = text.ResizeModeStretch;
        ModePadCenter.Content = text.ResizeModePadCenter;
        ModeAddMargins.Content = text.ResizeModeAddMargins;
        MarginTopLabel.Text = text.MarginTop;
        MarginBottomLabel.Text = text.MarginBottom;
        MarginLeftLabel.Text = text.MarginLeft;
        MarginRightLabel.Text = text.MarginRight;
        if (resizeModes)
        {
            ModePanel.Visibility = Visibility.Visible;
            ModePadCenter.IsChecked = true;
            Height = 480;
        }

        foreach (int size in MainViewModel.SizePresets)
        {
            var button = new Button
            {
                Content = size.ToString(),
                Margin = new Thickness(0, 0, 6, 6),
                Padding = new Thickness(10, 4, 10, 4),
                Tag = size
            };
            button.Click += (_, _) =>
            {
                WidthBox.Text = size.ToString();
                HeightBox.Text = size.ToString();
            };
            PresetPanel.Children.Add(button);
        }
    }

    public int ResultWidth { get; private set; }
    public int ResultHeight { get; private set; }
    public CanvasResizeMode ResultMode { get; private set; } = CanvasResizeMode.Stretch;
    public int ResultMarginLeft { get; private set; }
    public int ResultMarginTop { get; private set; }
    public int ResultMarginRight { get; private set; }
    public int ResultMarginBottom { get; private set; }

    private void OnModeChanged(object sender, RoutedEventArgs e)
    {
        if (!_resizeModes)
        {
            return;
        }

        bool add = ModeAddMargins.IsChecked == true;
        MarginGrid.Visibility = add ? Visibility.Visible : Visibility.Collapsed;
        WidthBox.IsEnabled = !add;
        HeightBox.IsEnabled = !add;
        PresetPanel.IsEnabled = !add;
        if (add)
        {
            SyncSizeFromMargins();
        }
    }

    private void OnMarginChanged(object sender, TextChangedEventArgs e)
    {
        if (ModeAddMargins.IsChecked == true)
        {
            SyncSizeFromMargins();
        }
    }

    private void SyncSizeFromMargins()
    {
        if (_syncingSize)
        {
            return;
        }

        if (!TryReadMargins(out int left, out int top, out int right, out int bottom))
        {
            return;
        }

        _syncingSize = true;
        WidthBox.Text = (_sourceWidth + left + right).ToString();
        HeightBox.Text = (_sourceHeight + top + bottom).ToString();
        _syncingSize = false;
    }

    private bool TryReadMargins(out int left, out int top, out int right, out int bottom)
    {
        left = top = right = bottom = 0;
        return int.TryParse(MarginLeftBox.Text, out left) && left >= 0
            && int.TryParse(MarginTopBox.Text, out top) && top >= 0
            && int.TryParse(MarginRightBox.Text, out right) && right >= 0
            && int.TryParse(MarginBottomBox.Text, out bottom) && bottom >= 0;
    }

    private void OnOk(object sender, RoutedEventArgs e)
    {
        if (_resizeModes && ModeAddMargins.IsChecked == true)
        {
            if (!TryReadMargins(out int left, out int top, out int right, out int bottom))
            {
                return;
            }

            int w = _sourceWidth + left + right;
            int h = _sourceHeight + top + bottom;
            if (w < 1 || h < 1 || w > IconDocument.MaxSide || h > IconDocument.MaxSide)
            {
                return;
            }

            ResultMode = CanvasResizeMode.AddMargins;
            ResultMarginLeft = left;
            ResultMarginTop = top;
            ResultMarginRight = right;
            ResultMarginBottom = bottom;
            ResultWidth = w;
            ResultHeight = h;
            DialogResult = true;
            return;
        }

        if (!int.TryParse(WidthBox.Text, out int width) || !int.TryParse(HeightBox.Text, out int height)
            || width < 1 || height < 1 || width > IconDocument.MaxSide || height > IconDocument.MaxSide)
        {
            return;
        }

        ResultWidth = width;
        ResultHeight = height;
        ResultMode = !_resizeModes || ModeStretch.IsChecked == true
            ? CanvasResizeMode.Stretch
            : CanvasResizeMode.PadCenter;
        DialogResult = true;
    }

    private void OnCancel(object sender, RoutedEventArgs e) => DialogResult = false;
}
