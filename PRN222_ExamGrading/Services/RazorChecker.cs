using AngleSharp;

namespace PRN222_ExamGrading.Services;

public class RazorChecker
{
    public async Task<bool> CheckRazorStructureAsync(string path)
    {
        var content = await File.ReadAllTextAsync(path);

        var context = BrowsingContext.New(Configuration.Default);
        var document = await context.OpenAsync(req => req.Content(content));

        // Check input
        var inputs = document.QuerySelectorAll("input");
        if (inputs.Length != 1)
        {
            Console.WriteLine($"❌ {Path.GetFileName(path)} - must have exactly 1 input, found {inputs.Length}");
            return false;
        }

        // Check table
        var table = document.QuerySelector("table");
        if (table == null)
        {
            Console.WriteLine($"❌ {Path.GetFileName(path)} - missing table");
            return false;
        }

        // Check table columns
        var headers = table.QuerySelectorAll("th").Select(th => th.TextContent.Trim()).ToList();
        var expectedCols = new[] { "Name", "Price", "Quantity" };
        if (!expectedCols.All(headers.Contains))
        {
            Console.WriteLine($"❌ {Path.GetFileName(path)} - missing columns: {string.Join(", ", expectedCols.Except(headers))}");
            return false;
        }

        Console.WriteLine($"✅ {Path.GetFileName(path)} passed FE check!");
        return true;
    }
}
