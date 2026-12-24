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
            // Input font (choose a font that supports rendering)
            string inputPath = "samples/SourceCodePro-Regular.otf";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Open the font
            var fontDef = new FontDefinition(FontType.OTF, new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Obtain glyph identifier for character 'A'
            GlyphId gid = null;
            if (font.Encoding != null)
            {
                gid = font.Encoding.UnicodeToGid('A');
            }
            else
            {
                GlyphId[] gids = font.GetGlyphsForText("A");
                if (gids != null && gids.Length > 0)
                {
                    gid = gids[0];
                }
            }

            if (gid == null)
            {
                Console.Error.WriteLine("Glyph not found for character 'A'.");
                Environment.ExitCode = 1;
                return;
            }

            // Retrieve the glyph
            var glyph = font.GetGlyphById(gid);
            if (glyph == null)
            {
                Console.Error.WriteLine("Failed to retrieve glyph.");
                Environment.ExitCode = 1;
                return;
            }

            // Extract path data
            var path = glyph.Path;
            var segments = path?.Segments;

            string outputPath = "output/glyph_A_path.txt";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
            using (var writer = new StreamWriter(outputPath))
            {
                if (segments != null)
                {
                    foreach (var seg in segments)
                    {
                        writer.WriteLine(seg.ToString());
                    }
                }
                else
                {
                    writer.WriteLine("No path segments.");
                }
            }

            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - glyph 'A' path saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
