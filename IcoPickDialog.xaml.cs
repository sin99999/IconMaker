using System.Windows;
using IconMaker.Core;

namespace IconMaker;

public partial class IcoPickDialog : Window
{
    public IcoPickDialog(UiStrings text, IReadOnlyList<IcoFrame> frames)
    {
        InitializeComponent();
        Title = text.PickIcoTitle;
        Prompt.Text = text.PickIcoPrompt;
        OkButton.Content = text.SizeOk;
        CancelButton.Content = text.SizeCancel;
        foreach (IcoFrame frame in frames)
        {
            SizeList.Items.Add($"{frame.Width} × {frame.Height}");
        }

        SizeList.SelectedIndex = 0;
        for (int i = 0; i < frames.Count; i++)
        {
            if (frames[i].Width * frames[i].Height > frames[SizeList.SelectedIndex].Width * frames[SizeList.SelectedIndex].Height)
            {
                SizeList.SelectedIndex = i;
            }
        }
    }

    public int SelectedIndex => SizeList.SelectedIndex;

    private void OnOk(object sender, RoutedEventArgs e)
    {
        if (SizeList.SelectedIndex < 0)
        {
            return;
        }

        DialogResult = true;
    }

    private void OnCancel(object sender, RoutedEventArgs e) => DialogResult = false;
}
