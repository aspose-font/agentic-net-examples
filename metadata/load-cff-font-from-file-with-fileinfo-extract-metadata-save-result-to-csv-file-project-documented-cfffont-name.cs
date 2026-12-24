using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Cff;

try
{
    // Hardcoded input and output paths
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

    // Load CFF font using FileInfo
    var fontFileInfo = new FileInfo(inputPath);
    var fontFileDef = new FontFileDefinition(fontFileInfo);
    var fontDef = new FontDefinition(FontType.CFF, fontFileDef);
    Font font = Font.Open(fontDef);

    // Extract metadata
    string fontName = font.FontName ?? "";
    string fontFamily = font.FontFamily ?? "";
    string style = font.Style ?? "";
    int numGlyphs = font.NumGlyphs;
    string postscriptNames = font.PostscriptNames?.ToString() ?? "";

    // Prepare CSV content
    var csvLines = new[]
    {
        "Property,Value",
        $"FontName,{EscapeCsv(fontName)}",
        $"FontFamily,{EscapeCsv(fontFamily)}",
        $"Style,{EscapeCsv(style)}",
        $"NumGlyphs,{numGlyphs}",
        $"PostscriptNames,{EscapeCsv(postscriptNames)}"
    };
    File.WriteAllLines(outputPath, csvLines);

    // Summary output
    Console.WriteLine($"Processed font \"{fontName}\" ({numGlyphs} glyphs), saved metadata to {outputPath}");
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
        return $"\"{field.Replace("\"", "\"\"")}\"";
    }
    return field;
}
