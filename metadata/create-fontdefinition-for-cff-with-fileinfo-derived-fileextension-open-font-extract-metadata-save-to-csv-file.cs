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

    // Create FontDefinition for CFF using FileInfo-derived FileExtension
    var fileInfo = new FileInfo(inputPath);
    var fileDef = new FontFileDefinition(fileInfo);
    var fontDef = new FontDefinition(FontType.CFF, fileDef);

    // Open the font
    Font font = Font.Open(fontDef);

    // Extract metadata
    string fontName = font.FontName ?? "N/A";
    string fontFamily = font.FontFamily ?? "N/A";
    string style = font.Style ?? "N/A";
    int numGlyphs = font.NumGlyphs;
    string fontType = font.FontType.ToString();

    // Prepare CSV content
    string csvHeader = "FontName,FontFamily,Style,NumGlyphs,FontType";
    string csvLine = $"{EscapeCsv(fontName)},{EscapeCsv(fontFamily)},{EscapeCsv(style)},{numGlyphs},{fontType}";
    string csvContent = $"{csvHeader}{Environment.NewLine}{csvLine}";

    // Write CSV file
    File.WriteAllText(outputPath, csvContent);

    // Summary output
    Console.WriteLine($"Saved metadata for {fontName} ({numGlyphs} glyphs) to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}

// Helper to escape CSV fields containing commas or quotes
static string EscapeCsv(string field)
{
    if (field.Contains('"') || field.Contains(',') || field.Contains('\n') || field.Contains('\r'))
    {
        field = field.Replace("\"", "\"\"");
        return $"\"{field}\"";
    }
    return field;
}
