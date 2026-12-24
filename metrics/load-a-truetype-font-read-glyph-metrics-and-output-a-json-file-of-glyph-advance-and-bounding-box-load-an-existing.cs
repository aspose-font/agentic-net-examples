using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded input and output paths
            string inputPath = "samples/Montserrat-Regular.ttf";
            string outputPath = "output/glyphs.json";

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
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Retrieve all glyph identifiers
            GlyphId[] glyphIds = font.GetAllGlyphIds();
            if (glyphIds == null)
                glyphIds = Array.Empty<GlyphId>();

            var glyphInfos = new List<object>();

            foreach (GlyphId gid in glyphIds)
            {
                // Get the glyph; handle possible missing glyphs
                Glyph glyph = font.GetGlyphById(gid);
                if (glyph == null)
                    continue;

                double advance = glyph.WidthVectorX;               // advance width
                double leftSide = glyph.LeftSidebearingX;          // left side bearing

                double bboxWidth = 0;
                double xMin = 0, yMin = 0, xMax = 0, yMax = 0;
                if (glyph.GlyphBBox != null)
                {
                    xMin = glyph.GlyphBBox.XMin;
                    yMin = glyph.GlyphBBox.YMin;
                    xMax = glyph.GlyphBBox.XMax;
                    yMax = glyph.GlyphBBox.YMax;
                    bboxWidth = xMax - xMin;
                }

                double rightSide = advance - leftSide - bboxWidth; // approximate right side bearing

                glyphInfos.Add(new
                {
                    Id = gid.ToString(),
                    Advance = advance,
                    LeftSideBearing = leftSide,
                    RightSideBearing = rightSide,
                    BoundingBox = new
                    {
                        XMin = xMin,
                        YMin = yMin,
                        XMax = xMax,
                        YMax = yMax
                    }
                });
            }

            // Serialize to JSON
            var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(glyphInfos, jsonOptions);
            File.WriteAllText(outputPath, json);

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) processed.");
            Console.WriteLine($"Glyph metrics written to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
