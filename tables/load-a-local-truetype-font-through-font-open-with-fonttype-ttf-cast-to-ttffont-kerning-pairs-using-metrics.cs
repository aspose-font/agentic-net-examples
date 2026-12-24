using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Ttf;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "samples/Montserrat-Regular.ttf";
            string outputPath = "output/kerning.json";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var fontDef = new FontDefinition(FontType.TTF, "ttf", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            if (font is not TtfFont ttfFont)
            {
                Console.Error.WriteLine($"Font is not a TrueType font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            GlyphId[] glyphIds = ttfFont.GetAllGlyphIds() ?? Array.Empty<GlyphId>();
            var kerningPairs = new List<object>();

            var metrics = ttfFont.Metrics;
            if (metrics != null)
            {
                foreach (var prev in glyphIds)
                {
                    foreach (var next in glyphIds)
                    {
                        double value = metrics.GetKerningValue(prev, next);
                        if (value != 0)
                        {
                            kerningPairs.Add(new
                            {
                                PrevGlyphId = prev.ToString(),
                                NextGlyphId = next.ToString(),
                                Kerning = value
                            });
                        }
                    }
                }
            }

            var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(kerningPairs, jsonOptions);
            File.WriteAllText(outputPath, json);

            Console.WriteLine($"{ttfFont.FontName} ({ttfFont.NumGlyphs} glyphs) - Kerning data written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
