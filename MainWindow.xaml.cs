using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using IconMaker.Core;
using Microsoft.Win32;

namespace IconMaker;

public partial class MainWindow : Window
{
    private readonly MainViewModel _vm;
    private bool _syncColor;
    private bool _allowClose;

    public MainWindow(MainViewModel viewModel)
    {
        _vm = viewModel;
        DataContext = _vm;
        InitializeComponent();
        BuildLanguageMenu();
        Editor.StrokeBegin += _vm.BeginStroke;
        Editor.StrokeMove += _vm.MoveStroke;
        Editor.StrokeEnd += _vm.EndStroke;
        Editor.ViewChanged += () => _vm.Zoom = Editor.Zoom;
        _vm.DocumentChanged += () => Editor.Reload();
        _vm.SelectionChanged += () => Editor.SetSelection(_vm.Selection);
        Editor.MarqueeCompleted += mask => _vm.ApplySelectionMask(mask);
        _vm.PropertyChanged += OnVmChanged;
        SyncEditorChrome();
        Picker.ColorChanged += (r, g, b) =>
        {
            if (_syncColor)
            {
                return;
            }

            _syncColor = true;
            _vm.R = r;
            _vm.G = g;
            _vm.B = b;
            _syncColor = false;
        };
        Picker.SetRgb(_vm.R, _vm.G, _vm.B);
        Editor.Attach(_vm.Document);
        PaintToolChrome();
        Loaded += (_, _) => SizePreviews();
        DpiChanged += (_, _) => SizePreviews();
    }

    private void OnVmChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(MainViewModel.R) or nameof(MainViewModel.G) or nameof(MainViewModel.B))
        {
            if (!_syncColor)
            {
                Picker.SetRgb(_vm.R, _vm.G, _vm.B);
            }
        }

        if (e.PropertyName is nameof(MainViewModel.Tool)
            or nameof(MainViewModel.PencilOn)
            or nameof(MainViewModel.BrushSize))
        {
            PaintToolChrome();
            SyncEditorChrome();
        }

        if (e.PropertyName is nameof(MainViewModel.Language) or nameof(MainViewModel.Text))
        {
            MarkLanguageMenu();
        }
    }

    private void BuildLanguageMenu()
    {
        LanguageMenu.Items.Clear();
        foreach (UiLanguage language in UiLanguages.All)
        {
            var item = new MenuItem
            {
                Header = UiLanguages.NativeName(language),
                IsCheckable = true,
                StaysOpenOnClick = true,
                Tag = language
            };
            item.Click += OnLanguageMenuClick;
            LanguageMenu.Items.Add(item);
        }

        MarkLanguageMenu();
    }

    private void MarkLanguageMenu()
    {
        foreach (object obj in LanguageMenu.Items)
        {
            if (obj is MenuItem item && item.Tag is UiLanguage language)
            {
                item.IsChecked = language == _vm.Language;
            }
        }
    }

    private void OnLanguageMenuClick(object sender, RoutedEventArgs e)
    {
        if (sender is MenuItem item && item.Tag is UiLanguage language)
        {
            _vm.SetLanguage(language);
            MarkLanguageMenu();
        }
    }

    private void SyncEditorChrome()
    {
        Editor.BrushSize = _vm.BrushSize;
        Editor.ShowBrushCursor = _vm.Tool is PaintTool.Pencil or PaintTool.Eraser;
        Editor.Marquee = _vm.Tool switch
        {
            PaintTool.RectSelect => CanvasMarquee.Rect,
            PaintTool.Lasso => CanvasMarquee.Lasso,
            _ => CanvasMarquee.Off
        };
    }

    private void SizePreviews()
    {
        double dip = VisualTreeHelper.GetDpi(this).PixelsPerDip;
        SetBox(Box16, 16 / dip);
        SetBox(Box32, 32 / dip);
        SetBox(Box48, 48 / dip);
        SetBox(Box48Black, 48 / dip);
        SetBox(Box48White, 48 / dip);
        SetBox(Box256, 256 / dip);
    }

    private static void SetBox(FrameworkElement box, double size)
    {
        box.Width = size;
        box.Height = size;
    }

    private void PaintToolChrome()
    {
        Mark(BtnPencil, _vm.Tool == PaintTool.Pencil);
        Mark(BtnEraser, _vm.Tool == PaintTool.Eraser);
        Mark(BtnEyedrop, _vm.Tool == PaintTool.Eyedrop);
        Mark(BtnFill, _vm.Tool == PaintTool.Fill);
        Mark(BtnWand, _vm.Tool == PaintTool.Wand);
        Mark(BtnRect, _vm.Tool == PaintTool.RectSelect);
        Mark(BtnLasso, _vm.Tool == PaintTool.Lasso);
    }

    private static void Mark(Button button, bool on)
    {
        button.BorderBrush = on ? new SolidColorBrush(Color.FromRgb(0, 120, 212)) : new SolidColorBrush(Color.FromRgb(187, 187, 187));
        button.BorderThickness = on ? new Thickness(2) : new Thickness(1);
    }

    private async void OnNew(object sender, RoutedEventArgs e)
    {
        if (!await ConfirmSaveAsync())
        {
            return;
        }

        var dialog = new SizeDialog(_vm.Text, _vm.Text.SizeDialogNew, 256, 256) { Owner = this };
        if (dialog.ShowDialog() != true)
        {
            return;
        }

        _vm.NewCanvas(dialog.ResultWidth, dialog.ResultHeight);
        Editor.Attach(_vm.Document);
    }

    private async void OnOpen(object sender, RoutedEventArgs e) => await OpenAsync();

    private async void OnSave(object sender, RoutedEventArgs e) => await SaveAsync(false);

    private async void OnSaveAs(object sender, RoutedEventArgs e) => await SaveAsync(true);

    private async void OnSaveIco(object sender, RoutedEventArgs e)
    {
        var dialog = new SaveFileDialog
        {
            Filter = _vm.Text.SaveIcoFilter,
            FileName = "icon.ico"
        };
        if (dialog.ShowDialog(this) != true)
        {
            return;
        }

        try
        {
            await _vm.SaveIcoAsync(dialog.FileName);
        }
        catch (Exception)
        {
            MessageBox.Show(_vm.Text.ErrorSave, _vm.Text.AppTitle);
        }
    }

    private async void OnSaveStore(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog();
        if (dialog.ShowDialog(this) != true)
        {
            return;
        }

        try
        {
            await _vm.SaveStorePackAsync(dialog.FolderName);
            if (Math.Min(_vm.Document.Width, _vm.Document.Height) < 256)
            {
                MessageBox.Show(_vm.Text.StoreSmallWarning, _vm.Text.AppTitle);
            }
        }
        catch (Exception)
        {
            MessageBox.Show(_vm.Text.ErrorSave, _vm.Text.AppTitle);
        }
    }

    private void OnExit(object sender, RoutedEventArgs e) => Close();

    private void OnCut(object sender, RoutedEventArgs e) => _vm.Cut();

    private void OnCopy(object sender, RoutedEventArgs e) => _vm.Copy();

    private void OnPaste(object sender, RoutedEventArgs e)
    {
        if (!_vm.TryPaste())
        {
            return;
        }

        Editor.Attach(_vm.Document);
    }

    private async void OnResize(object sender, RoutedEventArgs e)
    {
        var dialog = new SizeDialog(
            _vm.Text,
            _vm.Text.SizeDialogResize,
            _vm.Document.Width,
            _vm.Document.Height,
            resizeModes: true)
        {
            Owner = this
        };
        if (dialog.ShowDialog() != true)
        {
            return;
        }

        await _vm.ResizeAsync(
            dialog.ResultWidth,
            dialog.ResultHeight,
            dialog.ResultMode,
            dialog.ResultMarginLeft,
            dialog.ResultMarginTop,
            dialog.ResultMarginRight,
            dialog.ResultMarginBottom);
        Editor.Attach(_vm.Document);
    }

    private async void OnTrimTransparent(object sender, RoutedEventArgs e)
    {
        if (!await _vm.TrimTransparentAsync())
        {
            MessageBox.Show(_vm.Text.TrimEmptyMessage, _vm.Text.AppTitle);
            return;
        }

        Editor.Attach(_vm.Document);
    }

    private async void OnFitContent(object sender, RoutedEventArgs e)
    {
        if (!await _vm.FitContentToCanvasAsync())
        {
            MessageBox.Show(_vm.Text.TrimEmptyMessage, _vm.Text.AppTitle);
            return;
        }

        Editor.Reload();
    }

    private async void OnRotate45(object sender, RoutedEventArgs e)
    {
        await _vm.Rotate45Async();
        Editor.Attach(_vm.Document);
    }

    private async void OnRotate90Cw(object sender, RoutedEventArgs e)
    {
        await _vm.Rotate90Async(true);
        Editor.Attach(_vm.Document);
    }

    private async void OnRotate90Ccw(object sender, RoutedEventArgs e)
    {
        await _vm.Rotate90Async(false);
        Editor.Attach(_vm.Document);
    }

    private void OnSampleNearest(object sender, RoutedEventArgs e) => _vm.Sample = SampleMode.Nearest;

    private void OnSampleSmooth(object sender, RoutedEventArgs e) => _vm.Sample = SampleMode.Smooth;

    private void OnActual(object sender, RoutedEventArgs e) => Editor.ActualSize();

    private void OnFit(object sender, RoutedEventArgs e) => Editor.Fit();

    private void OnPencil(object sender, RoutedEventArgs e) => _vm.Tool = PaintTool.Pencil;

    private void OnEraser(object sender, RoutedEventArgs e) => _vm.Tool = PaintTool.Eraser;

    private void OnEyedrop(object sender, RoutedEventArgs e) => _vm.Tool = PaintTool.Eyedrop;

    private void OnFill(object sender, RoutedEventArgs e) => _vm.Tool = PaintTool.Fill;

    private void OnWand(object sender, RoutedEventArgs e) => _vm.Tool = PaintTool.Wand;

    private void OnRectSelect(object sender, RoutedEventArgs e) => _vm.Tool = PaintTool.RectSelect;

    private void OnLasso(object sender, RoutedEventArgs e) => _vm.Tool = PaintTool.Lasso;

    private void OnDeselect(object sender, RoutedEventArgs e) => _vm.ClearSelection();

    private void OnPreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.OriginalSource is TextBox)
        {
            return;
        }

        if (e.Key == Key.Space)
        {
            Editor.PanMode = true;
            Editor.Cursor = Cursors.Hand;
            e.Handled = true;
        }

        if (e.Key == Key.Escape)
        {
            _vm.ClearSelection();
            e.Handled = true;
        }

        if (e.Key == Key.Delete || e.Key == Key.Back)
        {
            if (_vm.HasSelection)
            {
                _vm.FillSelectionTransparent();
                e.Handled = true;
            }
        }

        if (Keyboard.Modifiers == ModifierKeys.Control)
        {
            if (e.Key == Key.O)
            {
                e.Handled = true;
                _ = OpenAsync();
            }
            else if (e.Key == Key.S)
            {
                e.Handled = true;
                _ = SaveAsync(false);
            }
            else if (e.Key == Key.X)
            {
                _vm.Cut();
                e.Handled = true;
            }
            else if (e.Key == Key.C)
            {
                _vm.Copy();
                e.Handled = true;
            }
            else if (e.Key == Key.V)
            {
                if (_vm.TryPaste())
                {
                    Editor.Attach(_vm.Document);
                }

                e.Handled = true;
            }
        }
    }

    private void OnPreviewKeyUp(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Space)
        {
            Editor.PanMode = false;
            SyncEditorChrome();
        }
    }

    private void OnDragOver(object sender, DragEventArgs e)
    {
        e.Effects = e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None;
        e.Handled = true;
    }

    private async void OnDrop(object sender, DragEventArgs e)
    {
        if (e.Data.GetData(DataFormats.FileDrop) is not string[] files || files.Length == 0)
        {
            return;
        }

        await OpenPathAsync(files[0]);
    }

    private async void OnClosing(object sender, CancelEventArgs e)
    {
        if (_allowClose)
        {
            return;
        }

        e.Cancel = true;
        if (_vm.Busy)
        {
            await HideThenCloseAsync();
            return;
        }

        if (!await ConfirmSaveAsync())
        {
            return;
        }

        await HideThenCloseAsync();
    }

    private async Task HideThenCloseAsync()
    {
        if (IsVisible)
        {
            Hide();
        }

        while (_vm.Busy)
        {
            await Task.Delay(50);
        }

        _allowClose = true;
        Close();
    }

    private async Task OpenAsync()
    {
        var dialog = new OpenFileDialog { Filter = _vm.Text.OpenFilter };
        if (dialog.ShowDialog(this) != true)
        {
            return;
        }

        await OpenPathAsync(dialog.FileName);
    }

    private async Task OpenPathAsync(string path)
    {
        if (_vm.Busy)
        {
            return;
        }

        if (!await ConfirmSaveAsync())
        {
            return;
        }

        try
        {
            if (Path.GetExtension(path).Equals(".ico", StringComparison.OrdinalIgnoreCase))
            {
                (byte[] file, IReadOnlyList<IcoFrame> frames) = _vm.ReadIco(path);
                IcoFrame frame = frames[0];
                if (frames.Count > 1)
                {
                    var pick = new IcoPickDialog(_vm.Text, frames) { Owner = this };
                    if (pick.ShowDialog() != true)
                    {
                        return;
                    }

                    frame = frames[pick.SelectedIndex];
                }

                LoadedImage ico = IcoReader.Decode(file, frame);
                _vm.LoadPixels(ico.Pixels, ico.Width, ico.Height, null, false);
            }
            else
            {
                LoadedImage loaded = await _vm.LoadPathAsync(path);
                if (loaded.JpegNoAlpha)
                {
                    MessageBox.Show(_vm.Text.JpegWarning, _vm.Text.AppTitle);
                }

                string? png = Path.GetExtension(path).Equals(".png", StringComparison.OrdinalIgnoreCase) ? path : null;
                _vm.LoadPixels(loaded.Pixels, loaded.Width, loaded.Height, png, false);
            }

            Editor.Attach(_vm.Document);
        }
        catch (InvalidDataException)
        {
            MessageBox.Show(_vm.Text.TooLarge, _vm.Text.AppTitle);
        }
        catch (Exception)
        {
            MessageBox.Show(_vm.Text.ErrorOpen, _vm.Text.AppTitle);
        }
    }

    private async Task<bool> SaveAsync(bool saveAs)
    {
        string? path = saveAs ? null : _vm.PngPath;
        if (string.IsNullOrEmpty(path))
        {
            var dialog = new SaveFileDialog
            {
                Filter = _vm.Text.SavePngFilter,
                FileName = "icon.png"
            };
            if (dialog.ShowDialog(this) != true)
            {
                return false;
            }

            path = dialog.FileName;
        }

        try
        {
            await _vm.SavePngAsync(path);
            return true;
        }
        catch (Exception)
        {
            MessageBox.Show(_vm.Text.ErrorSave, _vm.Text.AppTitle);
            return false;
        }
    }

    private async Task<bool> ConfirmSaveAsync()
    {
        if (!_vm.Dirty)
        {
            return true;
        }

        MessageBoxResult result = MessageBox.Show(
            _vm.Text.UnsavedMessage,
            _vm.Text.UnsavedTitle,
            MessageBoxButton.YesNoCancel,
            MessageBoxImage.Question);
        if (result == MessageBoxResult.Cancel)
        {
            return false;
        }

        if (result == MessageBoxResult.No)
        {
            return true;
        }

        return await SaveAsync(false);
    }
}
