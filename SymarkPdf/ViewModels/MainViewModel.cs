using System.IO;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using SymarkPdf.Services;

namespace SymarkPdf.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty] public partial string CurrentFileName { get; set; }
    
    public ObservableCollection<Bitmap> Pages { get; } = new();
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
            Pages.Clear();
            for (int i = 0; i < PageCount; i++)
            {
                var page = await _pdfRenderer.RenderPageAsync(path, i);
                Pages.Add(page);
            }
        }
    }
}