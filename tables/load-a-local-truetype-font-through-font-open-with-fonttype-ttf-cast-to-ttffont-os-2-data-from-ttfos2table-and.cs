using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.TtfTables;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/os2.csv";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Load the TrueType font
    Font font = Font.Open(FontType.TTF, inputPath);
    TtfFont ttfFont = font as TtfFont;
    if (ttfFont == null)
    {
        Console.Error.WriteLine("Failed to cast loaded font to TtfFont.");
        Environment.ExitCode = 1;
        return;
    }

    // Access OS/2 table
    TtfOs2Table os2Table = ttfFont.TtfTables?.Os2Table;
    if (os2Table == null)
    {
        Console.Error.WriteLine("OS/2 table not found in the font.");
        Environment.ExitCode = 1;
        return;
    }

    // Use reflection to get all public instance properties of the OS/2 table
    PropertyInfo[] properties = os2Table.GetType()
        .GetProperties(BindingFlags.Public | BindingFlags.Instance)
        .Where(p => p.CanRead)
        .ToArray();

    // Build CSV content
    string header = string.Join(",", properties.Select(p => p.Name));
    string values = string.Join(",", properties.Select(p =>
    {
        try
        {
            object? val = p.GetValue(os2Table);
            if (val == null) return "";
            // Escape commas and quotes
            string s = val.ToString() ?? "";
            if (s.Contains(',') || s.Contains('\"') || s.Contains('\n'))
                s = $"\"{s.Replace("\"", "\"\"")}\"";
            return s;
        }
        catch
        {
            return "";
        }
    }));
    string csvContent = header + Environment.NewLine + values;

    // Write CSV to output file
    File.WriteAllText(outputPath, csvContent);

    // Summary output
    Console.WriteLine($"{ttfFont.FontName} ({ttfFont.NumGlyphs} glyphs) OS/2 data saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
