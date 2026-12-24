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
            string inputPath = "samples/SourceCodePro-Regular.otf";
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

            // Load the font
            var fontDef = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Get all glyph IDs
            GlyphId[] glyphIds = font.GetAllGlyphIds() ?? Array.Empty<GlyphId>();

            var glyphReports = new List<GlyphReport>();

            foreach (var gid in glyphIds)
            {
                Glyph glyph = font.GetGlyphById(gid);
                var commands = new List<CommandReport>();

                if (glyph != null && !glyph.IsEmpty && glyph.Path != null)
                {
                    foreach (var segment in glyph.Path.Segments)
                    {
                        switch (segment)
                        {
                            case MoveTo move:
                                commands.Add(new CommandReport
                                {
                                    Command = "MoveTo",
                                    Points = new double[] { move.X, move.Y }
                                });
                                break;
                            case LineTo line:
                                commands.Add(new CommandReport
                                {
                                    Command = "LineTo",
                                    Points = new double[] { line.X, line.Y }
                                });
                                break;
                            case CurveTo curve:
                                commands.Add(new CommandReport
                                {
                                    Command = "CurveTo",
                                    Points = new double[]
                                    {
                                        curve.X1, curve.Y1,
                                        curve.X2, curve.Y2,
                                        curve.X3, curve.Y3
                                    }
                                });
                                break;
                            case ClosePath _:
                                commands.Add(new CommandReport
                                {
                                    Command = "ClosePath",
                                    Points = Array.Empty<double>()
                                });
                                break;
                        }
                    }
                }

                glyphReports.Add(new GlyphReport
                {
                    GlyphId = gid.ToString(),
                    Commands = commands
                });
            }

            // Serialize to JSON
            var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(glyphReports, jsonOptions);
            File.WriteAllText(outputPath, json);

            // Summary
            Console.WriteLine($"Processed {glyphReports.Count} glyphs from \"{font.FontName}\". JSON report written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }

    // DTO classes for JSON serialization
    private class GlyphReport
    {
        public string GlyphId { get; set; } = string.Empty;
        public List<CommandReport> Commands { get; set; } = new List<CommandReport>();
    }

    private class CommandReport
    {
        public string Command { get; set; } = string.Empty;
        public double[] Points { get; set; } = Array.Empty<double>();
    }
}
