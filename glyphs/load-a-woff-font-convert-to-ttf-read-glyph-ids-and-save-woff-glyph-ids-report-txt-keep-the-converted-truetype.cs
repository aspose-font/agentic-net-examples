using System;
using System.IO;
using System.Collections.Generic;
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
            string woffInputPath = "samples/Montserrat-Regular.woff";
            string otfInputPath = "samples/SourceCodePro-Regular.otf";
            string reportPath = "output/woff_glyph_ids_report.txt";

            // Verify input files exist
            if (!File.Exists(woffInputPath))
            {
                Console.Error.WriteLine($"File not found: {woffInputPath}");
                Environment.ExitCode = 1;
                return;
            }
            if (!File.Exists(otfInputPath))
            {
                Console.Error.WriteLine($"File not found: {otfInputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(reportPath));

            // Load the WOFF font
            var woffDef = new FontDefinition(FontType.TTF, "woff", new FileSystemStreamSource(woffInputPath));
            Font woffFont = Font.Open(woffDef);
            if (woffFont == null)
            {
                Console.Error.WriteLine("Failed to open WOFF font.");
                Environment.ExitCode = 1;
                return;
            }

            // Convert to TTF
            Font ttfFont = woffFont.Convert(FontType.TTF);
            if (ttfFont == null)
            {
                Console.Error.WriteLine("Failed to convert WOFF to TTF.");
                Environment.ExitCode = 1;
                return;
            }

            // Get all glyph IDs from the converted TTF
            GlyphId[] ttfGlyphIds = ttfFont.GetAllGlyphIds() ?? Array.Empty<GlyphId>();

            // Load an additional OTF font to demonstrate text glyph extraction
            var otfDef = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(otfInputPath));
            Font otfFont = Font.Open(otfDef);
            if (otfFont == null)
            {
                Console.Error.WriteLine("Failed to open OTF font.");
                Environment.ExitCode = 1;
                return;
            }

            string sampleText = "Hello, World!";
            GlyphId[] textGlyphIds = otfFont.GetGlyphsForText(sampleText) ?? Array.Empty<GlyphId>();

            // Build report content
            var lines = new List<string>();
            lines.Add("WOFF to TTF conversion report");
            lines.Add($"Source WOFF: {woffInputPath}");
            lines.Add($"Converted Font Name: {ttfFont.FontName}");
            lines.Add($"Total Glyphs in TTF: {ttfFont.NumGlyphs}");
            lines.Add("Glyph IDs:");
            foreach (var gid in ttfGlyphIds)
            {
                if (gid != null)
                {
                    uint numeric = gid.ToGlyphUInt32Id().Value;
                    lines.Add(numeric.ToString());
                }
            }

            lines.Add(string.Empty);
            lines.Add("Text glyph extraction from OTF font");
            lines.Add($"Source OTF: {otfInputPath}");
            lines.Add($"Sample text: \"{sampleText}\"");
            lines.Add("Glyph IDs for text (missing glyphs shown as <missing>):");
            foreach (var gid in textGlyphIds)
            {
                if (gid == null)
                {
                    lines.Add("<missing>");
                }
                else
                {
                    uint numeric = gid.ToGlyphUInt32Id().Value;
                    lines.Add(numeric.ToString());
                }
            }

            // Write the report
            File.WriteAllLines(reportPath, lines);

            // Summary output
            Console.WriteLine($"Converted {woffInputPath} to TTF with {ttfFont.NumGlyphs} glyphs.");
            Console.WriteLine($"Report written to {reportPath}.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
