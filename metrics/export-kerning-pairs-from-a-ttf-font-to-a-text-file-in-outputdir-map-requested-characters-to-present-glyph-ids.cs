using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/kerning.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Load the font
    var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    // Get all glyph IDs
    GlyphId[] allGlyphIds = font.GetAllGlyphIds();

    using (var writer = new StreamWriter(outputPath))
    {
        foreach (GlyphId prevId in allGlyphIds)
        {
            uint prevUnicode = font.Encoding.GidToUnicode(prevId);
            if (prevUnicode == 0) continue; // skip glyphs without Unicode mapping

            foreach (GlyphId nextId in allGlyphIds)
            {
                uint nextUnicode = font.Encoding.GidToUnicode(nextId);
                if (nextUnicode == 0) continue; // skip glyphs without Unicode mapping

                double kerning = font.Metrics.GetKerningValue(prevId, nextId);

                // Retain zero or negative kerning values
                if (kerning <= 0)
                {
                    writer.WriteLine($"{prevUnicode:X4} {nextUnicode:X4} {kerning}");
                }
            }
        }
    }

    // Summary output
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) kerning exported to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
