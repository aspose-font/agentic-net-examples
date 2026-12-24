using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Ttf;
using Aspose.Font.TtfHelpers;
using System.Drawing.Drawing2D;
using Aspose.Font.Renderers;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string inputPath = "samples/Montserrat-Regular.ttf";
            string outputPath = "output/widths.csv";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the TrueType font
            var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Cast to TtfFont
            TtfFont ttfFont = font as TtfFont;
            if (ttfFont == null)
            {
                Console.Error.WriteLine("Loaded font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            // Access the horizontal metrics table
            var hmtxTable = ttfFont.TtfTables?.HmtxTable;
            if (hmtxTable == null)
            {
                Console.Error.WriteLine("Horizontal metrics table (Hmtx) is not available.");
                Environment.ExitCode = 1;
                return;
            }

            // Get all glyph IDs
            GlyphId[] glyphIds = ttfFont.GetAllGlyphIds() ?? Array.Empty<GlyphId>();

            // Write CSV
            using (var writer = new StreamWriter(outputPath))
            {
                writer.WriteLine("GlyphId,Width");
                foreach (var gid in glyphIds)
                {
                    Glyph glyph = ttfFont.GetGlyphById(gid);
                    if (glyph != null)
                    {
                        double width = glyph.WidthVectorX;
                        writer.WriteLine($"{gid},{width}");
                    }
                }
            }

            // Summary output
            Console.WriteLine($"{ttfFont.FontName} ({ttfFont.NumGlyphs} glyphs) processed. CSV saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
