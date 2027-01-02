using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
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

    private void OnPageNumberChanged(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && sender is TextBox textBox)
        {
            if (int.TryParse(textBox.Text, out int userPageNumber))
            {
                if (DataContext is MainViewModel vm)
                {
                    double vectorY = vm.GetOffset(userPageNumber);
                    double vectorX = ScrollViewer.Offset.X;

                    ScrollViewer.Offset = new Vector(vectorX, vectorY);
                    ScrollViewer.Focus();
                }
            }

            textBox.Text = string.Empty;
        }
    }

    private void OnPageNumberFocusLost(object? sender, FocusChangedEventArgs eventArgs)
    {
        if (sender is TextBox textBox)
        {
            textBox.Text = string.Empty;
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