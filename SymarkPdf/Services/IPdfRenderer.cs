using System.Threading.Tasks;
using Avalonia.Media.Imaging;

namespace SymarkPdf.Services;

public interface IPdfRenderer
{
    Task<Bitmap> RenderPageAsync(string path, int pageIndex);
    Task<int> GetPageCountAsync(string path);
}