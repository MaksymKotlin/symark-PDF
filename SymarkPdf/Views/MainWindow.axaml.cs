using Avalonia.Controls;
using SymarkPdf.ViewModels;

namespace SymarkPdf.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }
    
    private async void ScrollChanged (object? sender, ScrollChangedEventArgs e)
    {
        if (sender is ScrollViewer offset && DataContext is MainViewModel vm)
        {
            await vm.UpdateCurrentPage(offset.Offset.Y, offset.Viewport.Height);
        }
    }
}