using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/SourceCodePro-Regular.otf";
    string outputPath = "output/SourceCodePro-Regular_kerning.txt";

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
    var fontDef = new FontDefinition(
        FontType.OTF,
        new FontFileDefinition("otf", new FileSystemStreamSource(inputPath))
    );
    Font font = Font.Open(fontDef);

    // Get all glyph IDs
    GlyphId[] glyphIds = font.GetAllGlyphIds();

    using (var writer = new StreamWriter(outputPath))
    {
        foreach (GlyphId leftId in glyphIds)
        {
            uint leftCode = font.Encoding.GidToUnicode(leftId);
            if (leftCode == 0) continue; // No Unicode mapping

            foreach (GlyphId rightId in glyphIds)
            {
                uint rightCode = font.Encoding.GidToUnicode(rightId);
                if (rightCode == 0) continue; // No Unicode mapping

                double kerning = font.Metrics.GetKerningValue(leftId, rightId);
                // Include zero, negative, and positive kerning values
                writer.WriteLine($"U+{leftCode:X4}\tU+{rightCode:X4}\t{kerning}");
            }
        }
    }

    Console.WriteLine($"Processed font '{font.FontName}' ({font.NumGlyphs} glyphs). Kerning pairs written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
