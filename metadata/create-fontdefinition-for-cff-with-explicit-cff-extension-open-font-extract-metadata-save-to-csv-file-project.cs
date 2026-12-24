using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Cff;

try
{
    // Default input and output paths
    string inputPath = "samples/Montserrat-Regular.cff";
    string outputPath = "output/font_metadata.csv";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Create FontDefinition for CFF with explicit "cff" extension
    var fontDef = new FontDefinition(
        FontType.CFF,
        "cff",
        new FileSystemStreamSource(inputPath)
    );

    // Open the font
    Font font = Font.Open(fontDef);

    // Extract metadata
    string fontName = font.FontName ?? "N/A";
    string fontFamily = font.FontFamily ?? "N/A";
    string style = font.Style ?? "N/A";
    string postscriptName = font.PostscriptNames?.ToString() ?? "N/A";
    string fontNames = font.FontNames?.ToString() ?? "N/A";

    // Write metadata to CSV
    using (var writer = new StreamWriter(outputPath))
    {
        writer.WriteLine("Property,Value");
        writer.WriteLine($"FontName,{EscapeCsv(fontName)}");
        writer.WriteLine($"FontFamily,{EscapeCsv(fontFamily)}");
        writer.WriteLine($"Style,{EscapeCsv(style)}");
        writer.WriteLine($"PostscriptNames,{EscapeCsv(postscriptName)}");
        writer.WriteLine($"FontNames,{EscapeCsv(fontNames)}");
        writer.WriteLine($"NumGlyphs,{font.NumGlyphs}");
    }

    // Summary output
    Console.WriteLine($"CFF font '{fontName}' (Family: {fontFamily}, Style: {style}) metadata saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}

// Helper to escape CSV fields
static string EscapeCsv(string field)
{
    if (field.Contains("\"") || field.Contains(",") || field.Contains("\n"))
    {
        field = field.Replace("\"", "\"\"");
        return $"\"{field}\"";
    }
    return field;
}
