using SymarkPdf.Models;

namespace SymarkPdf.Tests;

public class PageLayoutTests
{
    [Theory]
    [InlineData(0, 0)]
    [InlineData(111, 0)]
    [InlineData(112, 1)]
    [InlineData(336, 2)]
    [InlineData(5000, 2)]
    public void FindPage_ReturnsPageAtPosition(int position, int expected)
    {
        double[] pages = { 100, 100, 100 };
        int pageIndex = PageLayout.FindPage(position, pages, 1);
        Assert.Equal(expected, pageIndex);
    }

    [Fact]
    public void FindPage_UsesZoom()
    {
        double[] pages = { 100, 100, 100 };
        int pageIndex = PageLayout.FindPage(150, pages, 2);
        Assert.Equal(0, pageIndex);
    }

    [Theory]
    [InlineData(623, 1)]
    [InlineData(624, 2)]
    public void FindPage_WorksWithDifferentHeights(int position ,int expected)
    {
        double[] pages = { 100, 500, 1000 };
        int pageIndex = PageLayout.FindPage(position, pages, 1);
        Assert.Equal(expected, pageIndex);
    }

    [Fact]
    public void FindPage_ReturnsMinusOneForEmptyDocument()
    {
        int pageIndex = PageLayout.FindPage(624, [], 1);
        Assert.Equal(-1, pageIndex);
    }
    
    [Theory]
    [InlineData(1, 96)]
    [InlineData(2, 192)]
    [InlineData(0.35, 34)]
    [InlineData(5, 300)]
    public void Calculate_WorkingWithDifferentZooms(double zoom, int expected)
    {
        int dpi = PageLayout.CalculateDpi(zoom, 1);
        Assert.Equal(expected, dpi);
    }
    
    [Theory]
    [InlineData(1, 96)]
    [InlineData(2, 192)]
    [InlineData(1.25, 120)]
    public void Calculate_WorkingWithDifferentScreenScaling(double screenScaling, int expected)
    {
        int dpi = PageLayout.CalculateDpi(1, screenScaling);
        Assert.Equal(expected, dpi);
    }
    
    [Fact]
    public void Calculate_WorkingWithZoomAndScreenScaling()
    {
        int dpi = PageLayout.CalculateDpi(1.75, 1.25);
        Assert.Equal(210, dpi);
    }
}