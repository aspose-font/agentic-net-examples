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
            // Hardcoded input and output paths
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
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

            // Load the font using the correct FontDefinition for CFF
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Choose a character to extract (e.g., 'A')
            char character = 'A';

            // Ensure the font has an encoding
            if (font.Encoding == null)
            {
                Console.Error.WriteLine("Font encoding is null.");
                Environment.ExitCode = 1;
                return;
            }

            // Get the glyph identifier for the character
            GlyphId glyphId = font.Encoding.DecodeToGid(character);
            if (glyphId == null)
            {
                Console.Error.WriteLine($"Glyph not found for character '{character}'.");
                Environment.ExitCode = 1;
                return;
            }

            // Retrieve the glyph
            Glyph glyph = font.GetGlyphById(glyphId);
            if (glyph == null)
            {
                Console.Error.WriteLine($"Glyph object is null for ID {glyphId}.");
                Environment.ExitCode = 1;
                return;
            }

            // Prepare a list to hold command data
            var commands = new List<object>();

            // Process the glyph path if it exists
            if (glyph.Path != null && glyph.Path.Segments != null)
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
                            // Unknown segment type; ignore
                            break;
                    }
                }
            }

            // Build the result object
            var result = new
            {
                FontName = font.FontName,
                GlyphId = glyphId.ToString(),
                Character = character.ToString(),
                Commands = commands
            };

            // Serialize to JSON
            string json = JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });

            // Write JSON to output file
            File.WriteAllText(outputPath, json);

            // Summary output
            Console.WriteLine($"Extracted {commands.Count} path commands from glyph '{character}' (ID {glyphId}) in font '{font.FontName}'. Saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
