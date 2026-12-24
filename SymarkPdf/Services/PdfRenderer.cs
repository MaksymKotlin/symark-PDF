using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;


namespace SymarkPdf.Services;

public class PdfRenderer : IPdfRenderer
{
    public async Task<Bitmap> RenderPageAsync(string path, int pageIndex)
    {
        return await Task.Run(() =>
        {
            using var pdf = File.OpenRead(path);
            using var image = new MemoryStream();
            PDFtoImage.Conversion.SavePng(imageStream: image, pdfStream: pdf, page: pageIndex, options: new(Dpi: 300));
            image.Position = 0;

            return new Bitmap(image);
        });
    }

    public async Task<int> GetPageCountAsync(string path)
    {
        return await Task.Run(() =>
        {
            using var pdf = File.OpenRead(path); 

            return PDFtoImage.Conversion.GetPageCount(pdf);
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