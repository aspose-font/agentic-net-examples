using System;
using System.IO;
using System.Reflection;
using Aspose.Font;
using Aspose.Font.Ttf;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/maxp.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the font as TrueType
    Font font = Font.Open(FontType.TTF, inputPath);
    TtfFont ttfFont = (TtfFont)font;

    // Access the Maxp table
    var maxpTable = ttfFont.TtfTables?.MaxpTable;

    // Prepare output content
    var sb = new System.Text.StringBuilder();
    sb.AppendLine($"Font: {ttfFont.FontName}");
    sb.AppendLine($"Glyph Count: {ttfFont.NumGlyphs}");
    sb.AppendLine("Maxp Table Values:");

    if (maxpTable != null)
    {
        PropertyInfo[] properties = maxpTable.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
        foreach (var prop in properties)
        {
            try
            {
                object value = prop.GetValue(maxpTable);
                sb.AppendLine($"{prop.Name}: {value}");
            }
            catch
            {
                // Ignore properties that cannot be read
            }
        }
    }
    else
    {
        sb.AppendLine("Maxp table not available.");
    }

    // Write to output file
    File.WriteAllText(outputPath, sb.ToString());

    // Summary
    Console.WriteLine($"{ttfFont.FontName} ({ttfFont.NumGlyphs} glyphs) - Maxp data written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
