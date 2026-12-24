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
            // Hardcoded input and output paths
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/glyphs.csv";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            // Load the font using the correct FontDefinition for CFF
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Get all glyph IDs (handle possible null)
            GlyphId[] glyphIds = font.GetAllGlyphIds() ?? Array.Empty<GlyphId>();

            using var writer = new StreamWriter(outputPath);
            // CSV header
            writer.WriteLine("GlyphId,SegmentIndex,SegmentType,Params");

            foreach (GlyphId gid in glyphIds)
            {
                Glyph glyph = font.GetGlyphById(gid);
                if (glyph == null)
                {
                    // Skip missing glyphs
                    continue;
                }

                if (glyph.IsEmpty || glyph.Path == null)
                {
                    // Record empty glyph
                    writer.WriteLine($"{gid},,Empty,");
                    continue;
                }

                var segments = glyph.Path.Segments;
                if (segments == null)
                {
                    writer.WriteLine($"{gid},,Empty,");
                    continue;
                }

                int segmentIndex = 0;
                foreach (var seg in segments)
                {
                    string line;
                    switch (seg)
                    {
                        case MoveTo move:
                            line = $"{gid},{segmentIndex},MoveTo,\"{move.X},{move.Y}\"";
                            break;
                        case LineTo lineTo:
                            line = $"{gid},{segmentIndex},LineTo,\"{lineTo.X},{lineTo.Y}\"";
                            break;
                        case CurveTo curve:
                            line = $"{gid},{segmentIndex},CurveTo,\"{curve.X1},{curve.Y1},{curve.X2},{curve.Y2},{curve.X3},{curve.Y3}\"";
                            break;
                        case ClosePath:
                            line = $"{gid},{segmentIndex},ClosePath,";
                            break;
                        default:
                            line = $"{gid},{segmentIndex},Unknown,";
                            break;
                    }
                    writer.WriteLine(line);
                    segmentIndex++;
                }
            }

            Console.WriteLine($"Processed {glyphIds.Length} glyphs from font \"{font.FontName}\". Output written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
