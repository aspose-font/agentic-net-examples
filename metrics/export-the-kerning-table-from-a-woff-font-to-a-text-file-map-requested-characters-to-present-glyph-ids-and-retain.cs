using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.woff";
    string outputPath = "output/kerning.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the WOFF font (treated as TTF with "woff" extension)
    var fontDef = new FontDefinition(
        FontType.TTF,
        new FontFileDefinition("woff", new FileSystemStreamSource(inputPath))
    );
    Font font = Font.Open(fontDef);

    // Retrieve all glyph IDs
    GlyphId[] glyphIds = font.GetAllGlyphIds();

    using (var writer = new StreamWriter(outputPath))
    {
        foreach (GlyphId gid1 in glyphIds)
        {
            uint unicode1 = font.Encoding.GidToUnicode(gid1);
            foreach (GlyphId gid2 in glyphIds)
            {
                uint unicode2 = font.Encoding.GidToUnicode(gid2);
                double kerning = font.Metrics.GetKerningValue(gid1, gid2);

                // Retain zero and negative kerning values (skip positive values)
                if (kerning <= 0)
                {
                    string u1 = $"U+{unicode1:X4}";
                    string u2 = $"U+{unicode2:X4}";
                    writer.WriteLine($"{u1} {u2} {kerning}");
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
