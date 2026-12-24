using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;

namespace SymarkPdf.Services;

public interface IPdfRenderer
{
    Task<Bitmap> RenderPageAsync(string path, int pageIndex);
    Task<int> GetPageCountAsync(string path);
    Task<IList<SizeF>> GetPageSizesAsync(string path);
}