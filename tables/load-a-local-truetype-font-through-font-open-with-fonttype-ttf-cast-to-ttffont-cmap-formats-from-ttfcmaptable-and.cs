using System;
using System.IO;
using System.Collections.Generic;
using System.Reflection;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/cmapInfo.json";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Load the font as TrueType
    Font font = Font.Open(FontType.TTF, inputPath);
    if (font == null)
    {
        Console.Error.WriteLine("Failed to open the font.");
        Environment.ExitCode = 1;
        return;
    }

    // Cast to TtfFont
    TtfFont ttfFont = font as TtfFont;
    if (ttfFont == null)
    {
        Console.Error.WriteLine("The loaded font is not a TrueType font.");
        Environment.ExitCode = 1;
        return;
    }

    // Access the CMap table
    var cmapTable = ttfFont.TtfTables?.CMapTable;
    List<string> cmapFormats = new List<string>();
    if (cmapTable != null)
    {
        // Use reflection to list public properties representing formats
        foreach (PropertyInfo prop in cmapTable.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public))
        {
            // Skip properties that are not format tables (heuristic: name contains "Format")
            if (prop.Name.Contains("Format", StringComparison.OrdinalIgnoreCase))
            {
                cmapFormats.Add(prop.Name);
            }
        }

        // If no format-named properties were found, fall back to listing all property names
        if (cmapFormats.Count == 0)
        {
            foreach (PropertyInfo prop in cmapTable.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public))
            {
                cmapFormats.Add(prop.Name);
            }
        }
    }
    else
    {
        Console.Error.WriteLine("CMap table not available in the font.");
        Environment.ExitCode = 1;
        return;
    }

    // Prepare result object
    var result = new
    {
        FontName = ttfFont.FontName,
        NumGlyphs = ttfFont.NumGlyphs,
        CMapFormats = cmapFormats
    };

    // Serialize to JSON
    string json = JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });

    // Write JSON to file
    File.WriteAllText(outputPath, json);

    // Summary output
    Console.WriteLine($"Processed font \"{ttfFont.FontName}\" ({ttfFont.NumGlyphs} glyphs). CMap formats saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
