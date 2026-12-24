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
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the font (CFF format)
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Character to export
            char glyphChar = 'A';
            // Get glyph id for the character
            GlyphId gid = font.Encoding.DecodeToGid(glyphChar);
            // Retrieve the glyph
            Glyph glyph = font.GetGlyphById(gid);
            if (glyph == null)
            {
                Console.Error.WriteLine($"Glyph for character '{glyphChar}' not found.");
                Environment.ExitCode = 1;
                return;
            }

            // Prepare DTOs for JSON
            var segmentsDto = new List<object>();
            var path = glyph.Path;
            if (path != null && path.Segments != null)
            {
                foreach (var segment in path.Segments)
                {
                    switch (segment)
                    {
                        case MoveTo moveTo:
                            segmentsDto.Add(new
                            {
                                Command = "MoveTo",
                                X = moveTo.X,
                                Y = moveTo.Y
                            });
                            break;
                        case LineTo lineTo:
                            segmentsDto.Add(new
                            {
                                Command = "LineTo",
                                X = lineTo.X,
                                Y = lineTo.Y
                            });
                            break;
                        case CurveTo curveTo:
                            segmentsDto.Add(new
                            {
                                Command = "CurveTo",
                                X1 = curveTo.X1,
                                Y1 = curveTo.Y1,
                                X2 = curveTo.X2,
                                Y2 = curveTo.Y2,
                                X3 = curveTo.X3,
                                Y3 = curveTo.Y3
                            });
                            break;
                        case ClosePath _:
                            segmentsDto.Add(new
                            {
                                Command = "ClosePath"
                            });
                            break;
                        default:
                            // Unknown segment type; ignore or handle as needed
                            break;
                    }
                }
            }

            // Glyph identifier as numeric value
            uint glyphIdValue = gid.ToGlyphUInt32Id().Value;

            var glyphDto = new
            {
                GlyphId = glyphIdValue,
                Character = glyphChar.ToString(),
                Segments = segmentsDto
            };

            // Serialize to JSON
            var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(glyphDto, jsonOptions);
            File.WriteAllText(outputPath, json);

            // Summary output
            Console.WriteLine($"Exported {segmentsDto.Count} segments of glyph '{glyphChar}' (ID {glyphIdValue}) to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
