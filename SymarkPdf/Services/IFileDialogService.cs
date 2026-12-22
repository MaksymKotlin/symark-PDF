using System.Threading.Tasks;

namespace SymarkPdf.Services;

public interface IFileDialogService
{
    Task<string?> PickPdfAsync();
}