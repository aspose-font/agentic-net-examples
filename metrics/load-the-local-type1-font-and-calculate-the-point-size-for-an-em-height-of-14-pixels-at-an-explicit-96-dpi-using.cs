using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.cff";
    string outputPath = "output/report.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the font (CFF used as a Type1‑compatible example)
    var fontDef = new FontDefinition(
        FontType.CFF,
        new FontFileDefinition("cff", new FileSystemStreamSource(inputPath))
    );

    Font font = Font.Open(fontDef);

    // Gather font information
    string fontName = font.FontName;
    int glyphCount = font.NumGlyphs;

    // Calculate point size for 14‑pixel EM height at 96 DPI
    double pixels = 14.0;
    double dpi = 96.0;
    double pointSize = pixels * 72.0 / dpi; // = 10.5

    // Prepare report content
    string report = $"Font Name: {fontName}{Environment.NewLine}" +
                    $"Glyph Count: {glyphCount}{Environment.NewLine}" +
                    $"EM Height (pixels): {pixels}{Environment.NewLine}" +
                    $"DPI: {dpi}{Environment.NewLine}" +
                    $"Calculated Point Size: {pointSize:F2}{Environment.NewLine}";

    // Write report to file
    File.WriteAllText(outputPath, report);

    // Summary output
    Console.WriteLine($"Processed font \"{fontName}\" ({glyphCount} glyphs).");
    Console.WriteLine($"Point size for {pixels} px EM at {dpi} DPI: {pointSize:F2} pt.");
    Console.WriteLine($"Report saved to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
