using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/metadata.txt";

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
    var fontDef = new FontDefinition(FontType.TTF, "ttf", new FileSystemStreamSource(inputPath));
    Font font = Font.Open(fontDef);

    // Cast to TtfFont
    var ttfFont = font as TtfFont;
    if (ttfFont == null)
    {
        Console.Error.WriteLine("Loaded font is not a TrueType font.");
        Environment.ExitCode = 1;
        return;
    }

    // Retrieve glyph count from TtfMaxpTable if available, otherwise fallback to NumGlyphs
    int glyphCount = ttfFont.TtfTables?.MaxpTable?.NumGlyphs ?? ttfFont.NumGlyphs;

    // Save glyph count to metadata file
    File.WriteAllText(outputPath, glyphCount.ToString());

    // Summary output
    Console.WriteLine($"{ttfFont.FontName} ({glyphCount} glyphs) saved metadata to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
