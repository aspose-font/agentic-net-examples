using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Ttf;
using Aspose.Font.RenderingPath;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string inputPath = "samples/Montserrat-Regular.ttf";
            string outputPath = "output/glyph200.json";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the font using a FontDefinition with correct extension
            var fontDef = new FontDefinition(FontType.TTF,
                new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);

            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Cast to TtfFont to access TTF specific tables
            TtfFont ttfFont = font as TtfFont;
            if (ttfFont == null)
            {
                Console.Error.WriteLine("The loaded font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            // Find the GlyphId that corresponds to numeric ID 200
            GlyphId targetGlyphId = null;
            GlyphId[] allIds = font.GetAllGlyphIds();
            if (allIds != null)
            {
                foreach (var gid in allIds)
                {
                    // Convert to numeric ID
                    var numericId = gid.ToGlyphUInt32Id().Value;
                    if (numericId == 200)
                    {
                        targetGlyphId = gid;
                        break;
                    }
                }
            }

            if (targetGlyphId == null)
            {
                Console.Error.WriteLine("Glyph ID 200 not found in the font.");
                Environment.ExitCode = 1;
                return;
            }

            // Retrieve the glyph
            Glyph glyph = font.GetGlyphById(targetGlyphId);
            if (glyph == null)
            {
                Console.Error.WriteLine("Failed to retrieve glyph with ID 200.");
                Environment.ExitCode = 1;
                return;
            }

            // Prepare list of path commands
            var commands = new List<PathCommand>();

            if (!glyph.IsEmpty && glyph.Path != null)
            {
                foreach (var segment in glyph.Path.Segments)
                {
                    switch (segment)
                    {
                        case MoveTo move:
                            commands.Add(new PathCommand
                            {
                                Type = "MoveTo",
                                Points = new double[] { move.X, move.Y }
                            });
                            break;
                        case LineTo line:
                            commands.Add(new PathCommand
                            {
                                Type = "LineTo",
                                Points = new double[] { line.X, line.Y }
                            });
                            break;
                        case CurveTo curve:
                            commands.Add(new PathCommand
                            {
                                Type = "CurveTo",
                                Points = new double[]
                                {
                                    curve.X1, curve.Y1,
                                    curve.X2, curve.Y2,
                                    curve.X3, curve.Y3
                                }
                            });
                            break;
                        case ClosePath _:
                            commands.Add(new PathCommand
                            {
                                Type = "ClosePath",
                                Points = Array.Empty<double>()
                            });
                            break;
                        default:
                            // Unknown segment type; ignore
                            break;
                    }
                }
            }

            // Serialize commands to JSON
            var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(commands, jsonOptions);
            File.WriteAllText(outputPath, json);

            // Summary output
            Console.WriteLine($"Font: {font.FontName} ({font.NumGlyphs} glyphs), Output: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }

    // Simple DTO for JSON serialization of path commands
    class PathCommand
    {
        public string Type { get; set; }
        public double[] Points { get; set; }
    }
}
