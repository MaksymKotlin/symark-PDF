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
}