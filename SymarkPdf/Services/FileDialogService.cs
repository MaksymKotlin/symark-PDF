using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform.Storage;

namespace SymarkPdf.Services;

public class FileDialogService : IFileDialogService
{
    private readonly Window _window;
        
    public FileDialogService(Window window)
    {
        _window = window;
    }
    public async Task<string?> PickPdfAsync()
    {
        var files = await _window.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            AllowMultiple = false,
            FileTypeFilter = new[] { FilePickerFileTypes.Pdf }
        });

        if (files.Count == 0)
        {
            return null;
        }

        return files[0].TryGetLocalPath();
    }
}