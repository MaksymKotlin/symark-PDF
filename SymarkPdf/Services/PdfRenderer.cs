using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Media.Imaging;
using Avalonia.Platform;


namespace SymarkPdf.Services;

public class PdfRenderer : IPdfRenderer
{
    public async Task<Bitmap> RenderPageAsync(string path, int pageIndex, int dpi)
    {
        return await Task.Run(() =>
        {
            using var pdf = File.OpenRead(path);
            using var image = PDFtoImage.Conversion.ToImage(pdfStream: pdf, page: pageIndex, options: new(Dpi: dpi));
            return new Bitmap(PixelFormat.Bgra8888,
                AlphaFormat.Premul,
                data: image.GetPixels(),
                size: new PixelSize(image.Width, image.Height),
                dpi: new Vector(96, 96),
                stride: image.RowBytes);
        });
    }

    public async Task<IList<SizeF>> GetPageSizesAsync(string path)
    {
        return await Task.Run(() =>
        {
            using var pdf = File.OpenRead(path);

            return PDFtoImage.Conversion.GetPageSizes(pdf);
        });
    }
}