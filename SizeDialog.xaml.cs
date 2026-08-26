using System.Windows;
using System.Windows.Controls;
using IconMaker.Core;

namespace IconMaker;

public partial class SizeDialog : Window
{
    public SizeDialog(UiStrings text, string title, int width, int height)
    {
        InitializeComponent();
        Title = title;
        Caption.Text = title;
        WidthLabel.Text = text.SizeWidth;
        HeightLabel.Text = text.SizeHeight;
        OkButton.Content = text.SizeOk;
        CancelButton.Content = text.SizeCancel;
        WidthBox.Text = width.ToString();
        HeightBox.Text = height.ToString();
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

    private void OnOk(object sender, RoutedEventArgs e)
    {
        if (!int.TryParse(WidthBox.Text, out int w) || !int.TryParse(HeightBox.Text, out int h)
            || w < 1 || h < 1 || w > IconDocument.MaxSide || h > IconDocument.MaxSide)
        {
            return;
        }

        ResultWidth = w;
        ResultHeight = h;
        DialogResult = true;
    }

    private void OnCancel(object sender, RoutedEventArgs e) => DialogResult = false;
}
