using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/glyphs.txt";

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
            var fontDef = new FontDefinition(FontType.TTF, "otf", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Retrieve ascender and descender from metrics
            double ascender = font.Metrics?.TypoAscender ?? 0;
            double descender = font.Metrics?.TypoDescender ?? 0;

            // Get all glyph IDs
            GlyphId[] glyphIds = font.GetAllGlyphIds();
            if (glyphIds == null)
                glyphIds = Array.Empty<GlyphId>();

            int writtenCount = 0;
            using (var writer = new StreamWriter(outputPath))
            {
                foreach (var gid in glyphIds)
                {
                    // Get Unicode code point for the glyph, if any
                    uint unicode = 0;
                    if (font.Encoding != null)
                    {
                        unicode = font.Encoding.GidToUnicode(gid);
                    }

                    // Skip glyphs without a Unicode mapping
                    if (unicode == 0)
                        continue;

                    // Convert GlyphId to numeric value
                    uint gidValue = gid.ToGlyphUInt32Id().Value;

                    writer.WriteLine($"U+{unicode:X4}\tGlyphId={gidValue}\tAscender={ascender}\tDescender={descender}");
                    writtenCount++;
                }
            }

            Console.WriteLine($"Processed {writtenCount} glyphs from \"{font.FontName}\". Output written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
