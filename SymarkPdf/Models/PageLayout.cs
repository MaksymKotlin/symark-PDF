using System;
using System.Collections.Generic;

namespace SymarkPdf.Models;

public class PageLayout
{
    const int PageGap = 12; // pageGap must be equal to Margin in Views/MainWindow.axaml

    public static int FindPage(double position, IReadOnlyList<double> pages, double zoom)
    {
        double end = 0;
        for (int i = 0; i < pages.Count; i++)
        {
            end += (pages[i] + PageGap) * zoom;
            if (position < end)
            {
                return i;
            }
        }

        return pages.Count - 1;
    }

    public static double FindOffset(int pageNumber, IReadOnlyList<double> pages, double zoom)
    {
        double offset = 0;

        for (int i = 0; i < pageNumber - 1; i++)
        {
            offset = ((pages[i] + PageGap) * zoom) + offset;
        }

        return offset;
    }

    public static int CalculateDpi(double zoom, double screenScaling)
    {
        const int deviceIndependentPixels = 96;
        const int maxDpi = 300;
        int dpi = (int)Math.Ceiling(deviceIndependentPixels * zoom * screenScaling);
        if (dpi > maxDpi) dpi = maxDpi;

        return dpi;
    }

    public static double CalculateZoom(double windowWidth, double pageWidth)
    {
        double zoom = 1.0;
        if (windowWidth < pageWidth)
        {
            zoom = windowWidth / pageWidth;
        }

        return zoom;
    }
}