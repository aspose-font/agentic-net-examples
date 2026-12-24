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
        string inputPath = "samples/SourceCodePro-Regular.otf";
        string outputPath = "output/glyph_report.json";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            var fontDef = new FontDefinition(FontType.OTF, new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            GlyphId[] glyphIds = font.GetAllGlyphIds();
            var glyphInfos = new List<object>();

            foreach (GlyphId gid in glyphIds)
            {
                Glyph glyph = font.GetGlyphById(gid);
                var bbox = glyph.GlyphBBox;

                double xMin = bbox?.XMin ?? 0;
                double yMin = bbox?.YMin ?? 0;
                double xMax = bbox?.XMax ?? 0;
                double yMax = bbox?.YMax ?? 0;
                double advanceWidth = glyph.WidthVectorX;

                uint idValue = gid.ToGlyphUInt32Id().Value;

                var info = new
                {
                    GlyphId = idValue,
                    BoundingBox = new
                    {
                        XMin = xMin,
                        YMin = yMin,
                        XMax = xMax,
                        YMax = yMax
                    },
                    AdvanceWidth = advanceWidth
                };

                glyphInfos.Add(info);
            }

            string json = JsonSerializer.Serialize(glyphInfos, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(outputPath, json);

            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) -> {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
