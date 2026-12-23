using System.ComponentModel;
using System.IO;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SymarkPdf.Services;

namespace SymarkPdf.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty] public partial string CurrentFileName { get; set; }
    [ObservableProperty] public partial Bitmap? CurrentPage { get; set; }
    [ObservableProperty] public partial int PageCount { get; set; }
    private readonly IPdfRenderer _pdfRenderer;
    private readonly IFileDialogService _fileDialog;

    public MainViewModel(IFileDialogService fileDialog, IPdfRenderer pdfRenderer)
    {
        _fileDialog = fileDialog;
        CurrentFileName = "No file opened";
        _pdfRenderer = pdfRenderer;
    }

    [RelayCommand]
    private async Task OpenFileAsync()
    {
        string? path = await _fileDialog.PickPdfAsync();
        if (path != null)
        {
            CurrentFileName = Path.GetFileName(path);
            PageCount = await _pdfRenderer.GetPageCountAsync(path);
            CurrentPage = await _pdfRenderer.RenderPageAsync(path, PageCount - 1);
        }
    }
}