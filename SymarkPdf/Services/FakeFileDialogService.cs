using System.Threading.Tasks;

namespace SymarkPdf.Services;

public class FakeFileDialogService : IFileDialogService
{
    public async Task<string?> PickPdfAsync()
    {
        await Task.Delay(1000);
        return "fake.pdf";
    }
}