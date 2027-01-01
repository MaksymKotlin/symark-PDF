using System;
using Avalonia;
using Avalonia.Controls;
using SymarkPdf.ViewModels;

namespace SymarkPdf.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private double _lastZoom = 1;
    private Vector _lastOffset;


    private void OnDataContextChanged(object? sender, EventArgs e)
    {
        if (DataContext is MainViewModel vm)
        {
            vm.DocumentOpened += OnDocumentOpened;
        }
    }

    private void OnDocumentOpened()
    {
        _lastOffset = Vector.Zero;
        ScrollViewer.Offset = _lastOffset;
    }

    private async void ScrollChanged(object? sender, ScrollChangedEventArgs e)
    {
        if (sender is ScrollViewer offset && DataContext is MainViewModel vm)
        {
            if (Math.Abs(vm.Zoom - _lastZoom) > 1e-9)
            {
                double ratio = vm.Zoom / _lastZoom;
                _lastZoom = vm.Zoom;
                offset.Offset = _lastOffset * ratio;
            }

            _lastOffset = offset.Offset;
            await vm.UpdateCurrentPage(offset.Offset.Y, offset.Viewport.Height, offset.Viewport.Width);
        }
    }
}