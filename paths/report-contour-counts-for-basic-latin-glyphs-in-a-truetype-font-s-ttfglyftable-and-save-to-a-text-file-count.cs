using System;
using System.IO;
using System.Text;
using Aspose.Font;
using Aspose.Font.Glyphs;
using Aspose.Font.Sources;
using Aspose.Font.RenderingPath;
using Aspose.Font.TtfHelpers;
using Aspose.Font.Ttf;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string inputPath = "samples/Montserrat-Regular.ttf";
            string outputPath = "output/contour_counts.txt";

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
            var fontDef = new FontDefinition(
                FontType.TTF,
                new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath))
            );

            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Prepare to collect results
            var sb = new StringBuilder();
            int processed = 0;

            // Iterate over Basic Latin Unicode range (U+0020 to U+007E)
            for (int code = 0x20; code <= 0x7E; code++)
            {
                char ch = (char)code;
                GlyphId gid = font.Encoding.DecodeToGid(ch);
                Glyph glyph = font.GetGlyphById(gid);

                int contourCount = 0;

                if (glyph != null && glyph.Path != null && glyph.Path.Segments != null)
                {
                    foreach (var segment in glyph.Path.Segments)
                    {
                        if (segment is ClosePath)
                        {
                            contourCount++;
                        }
                    }
                }

                sb.AppendLine($"{code:X4} {ch} {contourCount}");
                processed++;
            }

            // Write results to file
            File.WriteAllText(outputPath, sb.ToString());

            // Summary
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - Processed {processed} basic Latin glyphs. Output written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
