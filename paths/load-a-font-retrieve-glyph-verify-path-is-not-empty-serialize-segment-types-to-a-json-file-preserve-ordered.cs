using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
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
            // Default input and output paths
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/glyph_A.json";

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
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Choose a character to extract glyph for
            char character = 'A';
            GlyphId gid = font.Encoding.DecodeToGid(character);
            Glyph glyph = font.GetGlyphById(gid);
            if (glyph == null)
            {
                Console.Error.WriteLine($"Glyph not found for character '{character}'.");
                Environment.ExitCode = 1;
                return;
            }

            // Prepare segment list
            var segments = new List<SegmentInfo>();

            bool hasPath = glyph.Path != null && !glyph.IsEmpty;
            if (hasPath)
            {
                foreach (IPathSegment seg in glyph.Path.Segments)
                {
                    switch (seg)
                    {
                        case MoveTo mt:
                            segments.Add(new SegmentInfo
                            {
                                Type = "MoveTo",
                                Points = new double[] { mt.X, mt.Y }
                            });
                            break;
                        case LineTo lt:
                            segments.Add(new SegmentInfo
                            {
                                Type = "LineTo",
                                Points = new double[] { lt.X, lt.Y }
                            });
                            break;
                        case CurveTo ct:
                            segments.Add(new SegmentInfo
                            {
                                Type = "CurveTo",
                                Points = new double[] { ct.X1, ct.Y1, ct.X2, ct.Y2, ct.X3, ct.Y3 }
                            });
                            break;
                        case ClosePath:
                            segments.Add(new SegmentInfo
                            {
                                Type = "ClosePath",
                                Points = Array.Empty<double>()
                            });
                            break;
                        default:
                            segments.Add(new SegmentInfo
                            {
                                Type = seg.GetType().Name,
                                Points = Array.Empty<double>()
                            });
                            break;
                    }
                }
            }

            // Serialize to JSON
            var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(segments, jsonOptions);
            File.WriteAllText(outputPath, json);

            // Summary output
            Console.WriteLine($"Font: {font.FontName}, Glyph: '{character}', Segments: {segments.Count}, Output: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }

    // DTO for JSON serialization
    private class SegmentInfo
    {
        public string Type { get; set; }
        public double[] Points { get; set; }
    }
}
