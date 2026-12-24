using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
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
            string inputPath = "samples/SourceCodePro-Regular.otf";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            var fontDef = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            string text = "A";
            GlyphId[] glyphIds = font.GetGlyphsForText(text);
            if (glyphIds == null || glyphIds.Length == 0)
            {
                Console.Error.WriteLine($"No glyphs found for text \"{text}\".");
                Environment.ExitCode = 1;
                return;
            }

            GlyphId glyphId = glyphIds[0];
            Glyph glyph = font.GetGlyphById(glyphId);
            if (glyph == null)
            {
                Console.Error.WriteLine("Glyph not found.");
                Environment.ExitCode = 1;
                return;
            }

            var commands = new List<object>();

            if (!glyph.IsEmpty && glyph.Path != null && glyph.Path.Segments != null)
            {
                foreach (var segment in glyph.Path.Segments)
                {
                    switch (segment)
                    {
                        case MoveTo move:
                            commands.Add(new
                            {
                                Type = "MoveTo",
                                Points = new double[] { move.X, move.Y }
                            });
                            break;
                        case LineTo line:
                            commands.Add(new
                            {
                                Type = "LineTo",
                                Points = new double[] { line.X, line.Y }
                            });
                            break;
                        case CurveTo curve:
                            commands.Add(new
                            {
                                Type = "CurveTo",
                                Points = new double[] { curve.X1, curve.Y1, curve.X2, curve.Y2, curve.X3, curve.Y3 }
                            });
                            break;
                        case ClosePath _:
                            commands.Add(new
                            {
                                Type = "ClosePath",
                                Points = Array.Empty<double>()
                            });
                            break;
                        default:
                            break;
                    }
                }
            }

            var outputData = new
            {
                FontName = font.FontName,
                GlyphId = glyphId.ToGlyphUInt32Id().Value,
                Commands = commands
            };

            string outputPath = "output/glyph_A.json";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
            var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(outputData, jsonOptions);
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
