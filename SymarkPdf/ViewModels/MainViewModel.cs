using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace SymarkPdf.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    public MainViewModel()
    {
        CurrentFileName = "No file opened";
    }

    [ObservableProperty] public partial string CurrentFileName { get; set; }

    [RelayCommand]
    private void OpenFile()
    {
        CurrentFileName = "test.pdf";
    }
}