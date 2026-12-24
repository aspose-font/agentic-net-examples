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
        const string inputPath = "samples/SourceCodePro-Regular.otf";
        const string outputPath = "output/glyphs.json";
        const double widthThreshold = 500.0;

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            var fontDef = new FontDefinition(FontType.OTF, new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);

            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            GlyphId[] allGlyphIds = font.GetAllGlyphIds();
            var result = new List<GlyphInfo>();

            foreach (var gid in allGlyphIds)
            {
                Glyph glyph = font.GetGlyphById(gid);
                if (glyph == null)
                    continue;

                double width = glyph.WidthVectorX;
                if (width > widthThreshold)
                {
                    uint numericId = gid.ToGlyphUInt32Id().Value;
                    result.Add(new GlyphInfo { GlyphId = numericId, WidthVectorX = width });
                }
            }

            string json = JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(outputPath, json);

            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - {result.Count} glyphs with WidthVectorX > {widthThreshold}.");
            Console.WriteLine($"Output written to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }

    private class GlyphInfo
    {
        public uint GlyphId { get; set; }
        public double WidthVectorX { get; set; }
    }
}
