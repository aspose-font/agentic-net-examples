using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.cff";
    string outputPath = "output/GlyphCountType1.json";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Load the font (CFF format, treated as Type1 for glyph count)
    var fontDef = new FontDefinition(FontType.CFF, new FontFileDefinition("cff", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    // Get glyph count
    int glyphCount = font.NumGlyphs;

    // Create JSON content
    string json = $"{{\"GlyphCount\":{glyphCount}}}";

    // Write JSON to file
    File.WriteAllText(outputPath, json);

    // Summary output
    Console.WriteLine($"{font.FontName} ({glyphCount} glyphs) saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
