using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Ttf;
using Aspose.Font.Sources;

try
{
    // Default input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/fontinfo.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Load the TrueType font
    Font font = Font.Open(FontType.TTF, inputPath);
    TtfFont ttfFont = font as TtfFont;
    if (ttfFont == null)
    {
        Console.Error.WriteLine("Failed to cast loaded font to TtfFont.");
        Environment.ExitCode = 1;
        return;
    }

    // Retrieve font information
    string fontName = ttfFont.FontName ?? "Unnamed";
    int glyphCount = ttfFont.NumGlyphs;
    bool tablesAvailable = ttfFont.TtfTables != null;

    // Prepare output content
    string content = $"Font Name: {fontName}{Environment.NewLine}" +
                     $"Glyph Count: {glyphCount}{Environment.NewLine}" +
                     $"Tables Available: {tablesAvailable}{Environment.NewLine}";

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Write information to the output file
    File.WriteAllText(outputPath, content);

    // Summary to console
    Console.WriteLine($"Processed font '{fontName}' with {glyphCount} glyphs. Output written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
