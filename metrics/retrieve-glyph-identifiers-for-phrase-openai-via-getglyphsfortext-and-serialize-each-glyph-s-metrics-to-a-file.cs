using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/SourceCodePro-Regular.otf";
    string outputPath = "output/OpenAI_glyphs.txt";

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

    // Retrieve glyph identifiers for the phrase "OpenAI"
    GlyphId[] glyphIds = font.GetGlyphsForText("OpenAI");

    // Serialize glyph metrics (projected plain values) to the output file
    using (var writer = new StreamWriter(outputPath))
    {
        if (glyphIds == null || glyphIds.Length == 0)
        {
            writer.WriteLine("No glyphs found for the text.");
        }
        else
        {
            foreach (var gid in glyphIds)
            {
                // Obtain the glyph object (may be null if missing)
                Glyph glyph = null;
                try
                {
                    glyph = font.GetGlyphById(gid);
                }
                catch
                {
                    // Ignore errors for missing glyphs
                }

                // Project plain values: GlyphId string and, if available, a simple metric placeholder
                string line = $"GlyphId: {gid}";
                if (glyph != null)
                {
                    // Example placeholder metric (advance width not directly exposed; using glyph's ToString)
                    line += $", GlyphInfo: {glyph}";
                }
                else
                {
                    line += ", GlyphInfo: MISSING";
                }

                writer.WriteLine(line);
            }
        }
    }

    // Summary output
    Console.WriteLine($"Processed font '{font.FontName}' ({font.NumGlyphs} glyphs). Glyph data written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
