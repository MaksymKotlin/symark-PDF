using System.IO;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using SymarkPdf.Services;

namespace SymarkPdf.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty] public partial string CurrentFileName { get; set; }

    public ObservableCollection<PageViewModel> Pages { get; } = new();
    [ObservableProperty] public partial int PageCount { get; set; }
    [ObservableProperty] public partial int ZoomIndex { get; set; }
    [ObservableProperty] public partial double Zoom { get; set; }
    public int firstPage { get; set; }
    public int lastPage { get; set; }
    [ObservableProperty] public partial string CurrentPageNumber { get; set; }
    private readonly IPdfRenderer _pdfRenderer;
    private readonly IFileDialogService _fileDialog;

    private static readonly double[] ZoomLevels =
        { 0.2, 0.5, 0.75, 0.90, 1, 1.1, 1.25, 1.50, 1.75, 2, 2.25, 2.50, 2.75, 3, 3.5, 4, 4.5, 5 };

    public MainViewModel(IFileDialogService fileDialog, IPdfRenderer pdfRenderer)
    {
        _fileDialog = fileDialog;
        CurrentFileName = "No file opened";
        _pdfRenderer = pdfRenderer;
        ZoomIndex = 4;
        Zoom = 1;
    }


    public void UpdateCurrentPage(double offset, double viewportHeight)
    {
        firstPage = FindPage(offset);
        lastPage = FindPage(offset + viewportHeight);

        if (firstPage == lastPage)
        {
            CurrentPageNumber = $"{firstPage}";
        }
        else
        {
            CurrentPageNumber = $"{firstPage}-{lastPage}";
        }
        
    }
    
    int FindPage(double position)
    {
        double end = 0;
        for (int i = 0; i < Pages.Count; i++)
        {
            end += (Pages[i].Height + 12) * Zoom;
            if (position < end)
            {
                return i + 1;
            }
        }

        return Pages.Count;
    }

    [RelayCommand]
    private async Task OpenFileAsync()
    {
        string? path = await _fileDialog.PickPdfAsync();
        if (path != null)
        {
            CurrentFileName = Path.GetFileName(path);
            var sizes = await _pdfRenderer.GetPageSizesAsync(path);
            PageCount = sizes.Count;
            Pages.Clear();
            for (int i = 0; i < PageCount; i++)
            {
                Pages.Add(new PageViewModel(sizes[i].Width, sizes[i].Height));
            }
        }
    }

    [RelayCommand]
    private void ZoomIn()
    {
        if (ZoomIndex < ZoomLevels.Length - 1)
        {
            ZoomIndex++;
            Zoom = ZoomLevels[ZoomIndex];
        }
    }

    [RelayCommand]
    private void ZoomOut()
    {
        if (ZoomIndex > 0)
        {
            ZoomIndex--;
            Zoom = ZoomLevels[ZoomIndex];
        }
    }

    [RelayCommand]
    private void ZoomDefault()
    {
        ZoomIndex = 4;
        Zoom = ZoomLevels[ZoomIndex];
    }
}