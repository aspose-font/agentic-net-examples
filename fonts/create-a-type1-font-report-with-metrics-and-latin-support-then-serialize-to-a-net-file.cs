using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;
using Aspose.Font.Ttf;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        // Default paths
        string inputPath = "samples/Montserrat-Regular.cff";
        string outputPath = "output/report.json";

        // Path safety checks
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            // Load the CFF font
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Gather glyph IDs
            GlyphId[] glyphIds = font.GetAllGlyphIds() ?? Array.Empty<GlyphId>();

            // Build glyph metrics list
            var glyphMetrics = new List<object>();
            foreach (var gid in glyphIds)
            {
                Glyph glyph = font.GetGlyphById(gid);
                if (glyph != null)
                {
                    glyphMetrics.Add(new { Id = gid.ToString(), Width = glyph.WidthVectorX });
                }
            }

            // Check Latin support (A‑Z, a‑z)
            string latinChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
            GlyphId[] latinGlyphs = font.GetGlyphsForText(latinChars);
            bool latinSupported = latinGlyphs != null && latinGlyphs.Length == latinChars.Length;

            // Prepare report object
            var report = new
            {
                FontName = font.FontName,
                NumGlyphs = font.NumGlyphs,
                LatinSupported = latinSupported,
                GlyphMetrics = glyphMetrics
            };

            // Serialize to JSON
            string json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(outputPath, json);

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs). Latin support: {latinSupported}. Report saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
