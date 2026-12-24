using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/SourceCodePro-Regular.otf";
    string outputPath = "output/glyphs.csv";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the font
    var fontDef = new FontDefinition(FontType.OTF, new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    // Retrieve all glyph IDs
    GlyphId[] glyphIds = font.GetAllGlyphIds();

    // Write CSV header and data
    using (var writer = new StreamWriter(outputPath))
    {
        writer.WriteLine("GlyphId,WidthVectorX,LeftSidebearingX");
        foreach (GlyphId gid in glyphIds)
        {
            Glyph glyph = font.GetGlyphById(gid);
            // If glyph is empty or null, output zeros
            double width = glyph?.WidthVectorX ?? 0;
            double leftSide = glyph?.LeftSidebearingX ?? 0;
            writer.WriteLine($"{gid},{width},{leftSide}");
        }
    }

    // Summary output
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) CSV written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
