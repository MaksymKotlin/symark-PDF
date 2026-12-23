using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using SymarkPdf.Services;
using SymarkPdf.ViewModels;
using SymarkPdf.Views;

namespace SymarkPdf;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var window = new MainWindow();
            window.DataContext = new MainViewModel(new FileDialogService(window), new PdfRenderer());
            desktop.MainWindow = window;
        }

        base.OnFrameworkInitializationCompleted();
    }
}