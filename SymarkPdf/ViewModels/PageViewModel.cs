using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;

namespace SymarkPdf.ViewModels;

public partial class PageViewModel : ViewModelBase
{
    public double Width { get; }
    public double Height { get; }
    public bool RenderFailed { get; set; }
    [ObservableProperty] public partial Bitmap? Picture { get; set; }

    public PageViewModel(double width, double height)
    {
        Width = width / 72.0 * 96;
        Height = height / 72.0 * 96;
        RenderFailed = false;
    }

    public void ClearPicture()
    {
        var pictureData = Picture;
        Picture = null;
        pictureData?.Dispose();
    }
}