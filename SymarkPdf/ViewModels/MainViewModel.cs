using System.ComponentModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SymarkPdf.Services;

namespace SymarkPdf.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty] public partial string CurrentFileName { get; set; }
    private readonly IFileDialogService _fileDialog;

    public MainViewModel(IFileDialogService fileDialog)
    {
        _fileDialog = fileDialog;
        CurrentFileName = "No file opened";
    }

    [RelayCommand]
    private async Task OpenFileAsync()
    {
        string? file = await _fileDialog.PickPdfAsync();
        if (file != null)
        {
            CurrentFileName = file;
        }
    }
}