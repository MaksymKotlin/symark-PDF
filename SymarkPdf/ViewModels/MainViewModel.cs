using System;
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
    public int FirstPage { get; set; }
    public int LastPage { get; set; }
    [ObservableProperty] public partial string CurrentPageNumber { get; set; }
    private readonly IPdfRenderer _pdfRenderer;
    private readonly IFileDialogService _fileDialog;
    private string? _path;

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


    public async Task UpdateCurrentPage(double offset, double viewportHeight)
    {
        if (Pages.Count == 0)
        {
            return;
        }
        FirstPage = FindPage(offset) + 1;
        LastPage = FindPage(offset + viewportHeight) + 1;

        if (FirstPage == LastPage)
        {
            CurrentPageNumber = $"{FirstPage}";
        }
        else
        {
            CurrentPageNumber = $"{FirstPage}-{LastPage}";
        }
        
        await RenderVisiblePagesAsync(FirstPage, LastPage);
        
    }
    
    int FindPage(double position)
    {
        double end = 0;
        for (int i = 0; i < Pages.Count; i++)
        {
            end += (Pages[i].Height + 12) * Zoom;
            if (position < end)
            {
                return i;
            }
        }

        return Pages.Count - 1;
    }

    [RelayCommand]
    private async Task OpenFileAsync()
    {
        string? path = await _fileDialog.PickPdfAsync();
        if (path != null)
        {
            _path = path;
            CurrentFileName = Path.GetFileName(_path);
            var sizes = await _pdfRenderer.GetPageSizesAsync(_path);
            PageCount = sizes.Count;
            Pages.Clear();
            for (int i = 0; i < PageCount; i++)
            {
                Pages.Add(new PageViewModel(sizes[i].Width, sizes[i].Height));
            }
        }
    }
    
    private async Task RenderVisiblePagesAsync(int first, int last)
    {
        if(_path == null) return;
        
        const int Margin = 2;
        int from = Math.Max(0, first - 1 - Margin);
        int to = Math.Min(Pages.Count - 1, last - 1 + Margin);
        
        for (int i = 0; i < PageCount; i++)
        {
            if (i < from || i > to)
            {
                var page = Pages[i];
                page.Picture = null;
            }
        }

        for (int i = from; i <= to; i++)
        {
            var page = Pages[i];
            if (page.Picture == null)
            {
                page.Picture = await _pdfRenderer.RenderPageAsync(_path, i);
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