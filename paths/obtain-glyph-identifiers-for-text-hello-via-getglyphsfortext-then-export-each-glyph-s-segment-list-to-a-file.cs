using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.RenderingPath;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded input and output paths
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputDir = "output";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists (will be called for each file later as well)
            Directory.CreateDirectory(outputDir);

            // Load the font
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Text to process
            string text = "Hello";

            // Get glyph identifiers for the text
            GlyphId[] glyphIds = font.GetGlyphsForText(text);
            if (glyphIds == null)
                glyphIds = Array.Empty<GlyphId>();

            // Process each glyph
            for (int i = 0; i < glyphIds.Length; i++)
            {
                GlyphId gid = glyphIds[i];
                Glyph glyph = font.GetGlyphById(gid);
                if (glyph == null)
                {
                    // Skip missing glyphs but continue processing
                    continue;
                }

                string outputPath = Path.Combine(outputDir, $"glyph_{i}_{gid}.txt");
                // Ensure directory exists for this file
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (var writer = new StreamWriter(outputPath))
                {
                    writer.WriteLine($"GlyphId: {gid}");
                    if (glyph.IsEmpty || glyph.Path == null)
                    {
                        writer.WriteLine("(empty glyph)");
                    }
                    else
                    {
                        foreach (var segment in glyph.Path.Segments)
                        {
                            switch (segment)
                            {
                                case MoveTo moveTo:
                                    writer.WriteLine($"MoveTo {moveTo.X} {moveTo.Y}");
                                    break;
                                case LineTo lineTo:
                                    writer.WriteLine($"LineTo {lineTo.X} {lineTo.Y}");
                                    break;
                                case CurveTo curveTo:
                                    writer.WriteLine($"CurveTo {curveTo.X1} {curveTo.Y1} {curveTo.X2} {curveTo.Y2} {curveTo.X3} {curveTo.Y3}");
                                    break;
                                case ClosePath _:
                                    writer.WriteLine("ClosePath");
                                    break;
                                default:
                                    writer.WriteLine($"UnknownSegment {segment.GetType().Name}");
                                    break;
                            }
                        }
                    }
                }
            }

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) processed {glyphIds.Length} glyphs. Output written to \"{outputDir}\".");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
