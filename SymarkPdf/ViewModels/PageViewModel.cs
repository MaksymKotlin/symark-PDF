using System.IO;
using System;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using SymarkPdf.Services;

namespace SymarkPdf.ViewModels;

public partial class PageViewModel : ViewModelBase
{
    public double Width { get; }
    public double Height { get; }
    [ObservableProperty] public partial Bitmap? Picture { get; set; }

    public PageViewModel(double width, double height)
    {
        Width = width / 72.0 * 96;
        Height = height / 72.0 * 96;
    }
}