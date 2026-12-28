using SymarkPdf.ViewModels;

namespace SymarkPdf.Tests;

public class PageViewModelTests
{
    [Fact]
    public void Constructor_ConvertsPointsToDip()
    {
        var page = new PageViewModel(72, 144);
        
        Assert.Equal(192, page.Height);
        Assert.Equal(96, page.Width);
    }
}
