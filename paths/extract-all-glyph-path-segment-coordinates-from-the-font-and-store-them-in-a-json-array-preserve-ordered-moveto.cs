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
        const string inputPath = "samples/Montserrat-Regular.cff";
        const string outputPath = "output/glyphs.json";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        try
        {
            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

            // Load the font
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Prepare collection for JSON serialization
            var glyphInfos = new List<GlyphInfo>();

            GlyphId[] allGlyphIds = font.GetAllGlyphIds() ?? Array.Empty<GlyphId>();
            foreach (var gid in allGlyphIds)
            {
                var glyph = font.GetGlyphById(gid);
                var segmentsInfo = new List<SegmentInfo>();

                if (glyph != null && !glyph.IsEmpty && glyph.Path?.Segments != null)
                {
                    foreach (IPathSegment segment in glyph.Path.Segments)
                    {
                        switch (segment)
                        {
                            case MoveTo moveTo:
                                segmentsInfo.Add(new SegmentInfo
                                {
                                    Type = "MoveTo",
                                    Coordinates = new double[] { moveTo.X, moveTo.Y }
                                });
                                break;
                            case LineTo lineTo:
                                segmentsInfo.Add(new SegmentInfo
                                {
                                    Type = "LineTo",
                                    Coordinates = new double[] { lineTo.X, lineTo.Y }
                                });
                                break;
                            case CurveTo curveTo:
                                segmentsInfo.Add(new SegmentInfo
                                {
                                    Type = "CurveTo",
                                    Coordinates = new double[]
                                    {
                                        curveTo.X1, curveTo.Y1,
                                        curveTo.X2, curveTo.Y2,
                                        curveTo.X3, curveTo.Y3
                                    }
                                });
                                break;
                            case ClosePath _:
                                segmentsInfo.Add(new SegmentInfo
                                {
                                    Type = "ClosePath",
                                    Coordinates = Array.Empty<double>()
                                });
                                break;
                            default:
                                // Unknown segment type; ignore or handle as needed
                                break;
                        }
                    }
                }

                glyphInfos.Add(new GlyphInfo
                {
                    GlyphId = gid.ToString(),
                    Segments = segmentsInfo
                });
            }

            // Serialize to JSON
            var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(glyphInfos, jsonOptions);
            File.WriteAllText(outputPath, json);

            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) processed. Output written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }

    private class GlyphInfo
    {
        public string GlyphId { get; set; } = string.Empty;
        public List<SegmentInfo> Segments { get; set; } = new List<SegmentInfo>();
    }

    private class SegmentInfo
    {
        public string Type { get; set; } = string.Empty;
        public double[] Coordinates { get; set; } = Array.Empty<double>();
    }
}
