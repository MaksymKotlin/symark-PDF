using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Linq;
using SymarkPdf.Services;
using SymarkPdf.Models;

namespace SymarkPdf.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty] public partial string? CurrentFileName { get; set; }
    [ObservableProperty] public partial string? CurrentFileNameError { get; set; }
    [ObservableProperty] public partial string? CorruptedPageError { get; set; }
    public ObservableCollection<PageViewModel> Pages { get; } = new();
    [ObservableProperty] public partial int PageCount { get; set; }
    [ObservableProperty] public partial double Zoom { get; set; }
    public int FirstPage { get; set; }
    public int LastPage { get; set; }
    public double ViewportWidth { get; set; }
    public double ViewportHeight { get; set; }
    public event Action? DocumentOpened;
    [ObservableProperty] public partial string? CurrentPageNumber { get; set; }
    private readonly IPdfRenderer _pdfRenderer;
    private readonly IFileDialogService _fileDialog;
    private string? _path;
    private int _from;
    private int _to;
    private bool _isRendering;

    private static readonly double[] ZoomLevels =
        { 0.2, 0.5, 0.75, 0.90, 1, 1.1, 1.25, 1.50, 1.75, 2, 2.25, 2.50, 2.75, 3, 3.5, 4, 4.5, 5 };

    public MainViewModel(IFileDialogService fileDialog, IPdfRenderer pdfRenderer)
    {
        _fileDialog = fileDialog;
        CurrentFileName = "No file opened";
        CurrentFileNameError = null;
        CorruptedPageError = null;
        _pdfRenderer = pdfRenderer;
        Zoom = 1;
    }

    [RelayCommand]
    private async Task OpenFileAsync()
    {
        string? path = await _fileDialog.PickPdfAsync();
        if (path != null)
        {
            try
            {
                var sizes = await _pdfRenderer.GetPageSizesAsync(path);
                _path = path;
                CurrentFileName = Path.GetFileName(_path);
                CurrentFileNameError = null;
                PageCount = sizes.Count;

                for (int i = 0; i < Pages.Count; i++)
                {
                    Pages[i].ClearPicture();
                    CorruptedPageError = null;
                }

                Pages.Clear();
                for (int i = 0; i < PageCount; i++)
                {
                    Pages.Add(new PageViewModel(sizes[i].Width, sizes[i].Height));
                }

                Zoom = PageLayout.CalculateZoom(ViewportWidth, Pages[0].Width);

                DocumentOpened?.Invoke();

                if (ViewportHeight > 0 && ViewportWidth > 0)
                {
                    await UpdateCurrentPage(0, ViewportHeight, ViewportWidth);
                }
            }
            catch (Exception ex)
            {
                CurrentFileNameError = Path.GetFileName(path) + " - " + ex.Message;
            }
        }
    }

    public double GetOffset(int userPageNumber)
    {
        IReadOnlyList<double> pages = Pages.Select(p => p.Height).ToList();

        if (pages.Count == 0)
        {
            return 0;
        }

        userPageNumber = Math.Clamp(userPageNumber, 1, pages.Count);

        double offsetY = PageLayout.FindOffset(userPageNumber, pages, Zoom);
        return offsetY;
    }

    [RelayCommand]
    private void ZoomIn()
    {
        for (int i = 0; i < ZoomLevels.Length; i++)
        {
            if (Zoom < ZoomLevels[i])
            {
                Zoom = ZoomLevels[i];
                return;
            }
        }
    }

    [RelayCommand]
    private void ZoomOut()
    {
        for (int i = ZoomLevels.Length - 1; i >= 0; i--)
        {
            if (Zoom > ZoomLevels[i])
            {
                Zoom = ZoomLevels[i];
                return;
            }
        }
    }

    [RelayCommand]
    private void ZoomDefault()
    {
        Zoom = 1;
    }

    public async Task UpdateCurrentPage(double offset, double viewportHeight, double viewportWidth)
    {
        ViewportWidth = viewportWidth;
        ViewportHeight = viewportHeight;

        if (Pages.Count == 0)
        {
            return;
        }

        IReadOnlyList<double> pages = Pages.Select(p => p.Height).ToList();

        FirstPage = PageLayout.FindPage(offset, pages, Zoom) + 1;
        LastPage = PageLayout.FindPage(offset + viewportHeight, pages, Zoom) + 1;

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


    private int FindMissingPage(int from, int to)
    {
        for (int i = from; i <= to; i++)
        {
            if ((Pages[i].Picture == null || Pages[i].CurrentDpi != PageLayout.CalculateDpi(Zoom, 1)) &&
                Pages[i].RenderFailed == false)
            {
                return i;
            }
        }

        return -1;
    }


    private async Task RenderVisiblePagesAsync(int first, int last)
    {
        if (_path == null) return;

        const int margin = 2;
        _from = Math.Max(0, first - 1 - margin);
        _to = Math.Min(Pages.Count - 1, last - 1 + margin);

        for (int i = 0; i < PageCount; i++)
        {
            if (i < _from || i > _to)
            {
                var page = Pages[i];
                page.ClearPicture();
            }
        }

        if (_isRendering) return;
        _isRendering = true;

        int missingPage = FindMissingPage(_from, _to);

        try
        {
            while (missingPage != -1)
            {
                try
                {
                    var page = Pages[missingPage];
                    int dpi = PageLayout.CalculateDpi(Zoom, 1);

                    var oldPicture = page.Picture;
                    page.Picture = await _pdfRenderer.RenderPageAsync(_path, missingPage, dpi);
                    page.CurrentDpi = dpi;

                    oldPicture?.Dispose();


                    if (missingPage < _from || missingPage > _to)
                    {
                        page.ClearPicture();
                    }
                }
                catch (Exception e)
                {
                    CorruptedPageError = "Page " + (missingPage + 1) + " could not be displayed. " + e.Message;
                    Pages[missingPage].RenderFailed = true;
                }

                missingPage = FindMissingPage(_from, _to);
            }
        }
        finally
        {
            _isRendering = false;
        }
    }
}