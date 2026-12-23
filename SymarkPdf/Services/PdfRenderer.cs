using System.IO;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;


namespace SymarkPdf.Services;

public class PdfRenderer : IPdfRenderer
{
    public async Task<Bitmap> RenderPageAsync(string path, int pageIndex)
    {
        using var pdf = File.OpenRead(path);
        using var image = new MemoryStream();
        PDFtoImage.Conversion.SavePng(imageStream: image, pdfStream: pdf, page: pageIndex);
        image.Position = 0;

        return new Bitmap(image);
    }
}