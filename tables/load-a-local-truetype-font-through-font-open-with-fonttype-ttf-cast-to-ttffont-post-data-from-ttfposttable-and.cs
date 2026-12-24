using System;
using System.IO;
using System.Reflection;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.TtfTables;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/post_table.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Load the font as TrueType
    Font font = Font.Open(FontType.TTF, inputPath);
    TtfFont ttfFont = font as TtfFont;
    if (ttfFont == null)
    {
        Console.Error.WriteLine("Failed to cast loaded font to TtfFont.");
        Environment.ExitCode = 1;
        return;
    }

    // Access the Post table (may be null)
    TtfPostTable? postTable = ttfFont.TtfTables?.PostTable;

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Write Post table information to the output file
    using (var writer = new StreamWriter(outputPath))
    {
        if (postTable != null)
        {
            writer.WriteLine($"Post table for font: {ttfFont.FontName}");
            PropertyInfo[] props = postTable.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public);
            foreach (var prop in props)
            {
                object? value;
                try
                {
                    value = prop.GetValue(postTable);
                }
                catch (Exception ex)
                {
                    value = $"<error retrieving value: {ex.Message}>";
                }
                writer.WriteLine($"{prop.Name}: {value ?? "null"}");
            }
        }
        else
        {
            writer.WriteLine("Post table not available for this font.");
        }
    }

    // Summary output
    Console.WriteLine($"Font: {ttfFont.FontName} ({ttfFont.NumGlyphs} glyphs) – Post table written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
