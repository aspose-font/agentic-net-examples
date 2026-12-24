using System;
using System.IO;
using System.Text;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        try
        {
            // Input and output paths (hard‑coded)
            string woffInputPath = "samples/Montserrat-Regular.woff";
            string otherFontPath = "samples/SourceCodePro-Regular.otf";
            string reportPath = "output/woff_metrics_report.txt";

            // Verify input files exist
            if (!File.Exists(woffInputPath))
            {
                Console.Error.WriteLine($"File not found: {woffInputPath}");
                Environment.ExitCode = 1;
                return;
            }
            if (!File.Exists(otherFontPath))
            {
                Console.Error.WriteLine($"File not found: {otherFontPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(reportPath));

            var reportBuilder = new StringBuilder();

            // -------------------------------------------------
            // Load WOFF font and convert to TTF
            // -------------------------------------------------
            var woffDef = new FontDefinition(
                FontType.TTF,
                new FontFileDefinition("woff", new FileSystemStreamSource(woffInputPath))
            );

            Font woffFont = Font.Open(woffDef);
            if (woffFont == null)
            {
                Console.Error.WriteLine("Failed to open WOFF font.");
                Environment.ExitCode = 1;
                return;
            }

            Font ttfFont = woffFont.Convert(FontType.TTF);
            if (ttfFont == null)
            {
                Console.Error.WriteLine("Failed to convert WOFF to TTF.");
                Environment.ExitCode = 1;
                return;
            }

            // Read metrics from the converted TTF font
            var metrics = ttfFont.Metrics;
            reportBuilder.AppendLine("=== WOFF → TTF Conversion Report ===");
            reportBuilder.AppendLine($"Original WOFF Font: {woffFont.FontName}");
            reportBuilder.AppendLine($"Converted TTF Font: {ttfFont.FontName}");
            reportBuilder.AppendLine($"Number of Glyphs: {ttfFont.NumGlyphs}");

            // Project some common metric values (if available)
            // Use reflection as a safety net for properties that may differ between versions
            void AppendMetric(string name, object value)
            {
                reportBuilder.AppendLine($"{name}: {value}");
            }

            try { AppendMetric("UnitsPerEm", metrics.GetType().GetProperty("UnitsPerEm")?.GetValue(metrics) ?? "N/A"); } catch { }
            try { AppendMetric("Ascender", metrics.GetType().GetProperty("Ascender")?.GetValue(metrics) ?? "N/A"); } catch { }
            try { AppendMetric("Descender", metrics.GetType().GetProperty("Descender")?.GetValue(metrics) ?? "N/A"); } catch { }
            try { AppendMetric("LineGap", metrics.GetType().GetProperty("LineGap")?.GetValue(metrics) ?? "N/A"); } catch { }

            // -------------------------------------------------
            // Load another local font and inspect glyphs for sample text
            // -------------------------------------------------
            var otherDef = new FontDefinition(
                FontType.OTF,
                new FontFileDefinition("otf", new FileSystemStreamSource(otherFontPath))
            );

            Font otherFont = Font.Open(otherDef);
            if (otherFont == null)
            {
                Console.Error.WriteLine("Failed to open the secondary font.");
                Environment.ExitCode = 1;
                return;
            }

            string sampleText = "Hello, World!";
            GlyphId[] glyphIds = otherFont.GetGlyphsForText(sampleText);
            if (glyphIds == null)
            {
                Console.Error.WriteLine("Failed to retrieve glyph IDs for the sample text.");
                Environment.ExitCode = 1;
                return;
            }

            reportBuilder.AppendLine();
            reportBuilder.AppendLine("=== Glyph Inspection for Sample Text ===");
            reportBuilder.AppendLine($"Font: {otherFont.FontName}");
            reportBuilder.AppendLine($"Sample Text: \"{sampleText}\"");
            reportBuilder.AppendLine($"Total Glyphs Requested: {glyphIds.Length}");

            var missingGlyphs = new StringBuilder();
            for (int i = 0; i < glyphIds.Length; i++)
            {
                GlyphId gid = glyphIds[i];
                uint unicode = otherFont.Encoding.GidToUnicode(gid);
                if (unicode == 0)
                {
                    missingGlyphs.AppendLine($"  Position {i}: Missing glyph for character '{sampleText[i]}'");
                }
            }

            if (missingGlyphs.Length > 0)
            {
                reportBuilder.AppendLine("Missing Glyphs:");
                reportBuilder.Append(missingGlyphs);
            }
            else
            {
                reportBuilder.AppendLine("All characters mapped to glyphs successfully.");
            }

            // Write the report to file
            File.WriteAllText(reportPath, reportBuilder.ToString());

            // Summary output
            Console.WriteLine($"Report generated: {reportPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
