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
}