using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Ttf;
using Aspose.Font.TtfHelpers;

class Program
{
    static void Main()
    {
        // Hard‑coded paths
        string type1FontPath = "samples/Montserrat-Regular.cff";
        string otherFontPath = "samples/SourceCodePro-Regular.otf";
        string reportPath = "output/type1_metrics_report.txt";

        try
        {
            // Verify input files exist
            if (!File.Exists(type1FontPath))
            {
                Console.Error.WriteLine($"File not found: {type1FontPath}");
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

            // Load the CFF (treated as Type‑1) font
            var cffDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(type1FontPath));
            Font cffFont = Font.Open(cffDef);
            if (cffFont == null)
            {
                Console.Error.WriteLine("Failed to open CFF font.");
                Environment.ExitCode = 1;
                return;
            }

            // Convert to TrueType (TTF)
            Font ttfFont = cffFont.Convert(FontType.TTF);
            if (ttfFont == null)
            {
                Console.Error.WriteLine("Conversion to TTF failed.");
                Environment.ExitCode = 1;
                return;
            }

            // Cast to TtfFont to access metrics
            var ttf = ttfFont as Aspose.Font.Ttf.TtfFont;
            if (ttf == null)
            {
                Console.Error.WriteLine("Converted font is not a TTF font.");
                Environment.ExitCode = 1;
                return;
            }

            var metrics = ttf.Metrics as Aspose.Font.Ttf.TtfFontMetrics;
            if (metrics == null)
            {
                Console.Error.WriteLine("Unable to retrieve TTF metrics.");
                Environment.ExitCode = 1;
                return;
            }

            // Load another font for glyph handling
            var otherDef = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(otherFontPath));
            Font otherFont = Font.Open(otherDef);
            if (otherFont == null)
            {
                Console.Error.WriteLine("Failed to open secondary font.");
                Environment.ExitCode = 1;
                return;
            }

            // Sample text (includes a character that may be missing)
            string sampleText = "Hello, World! 𠜎";

            // Get glyph IDs for the text
            GlyphId[] glyphIds = otherFont.GetGlyphsForText(sampleText);
            int missingGlyphCount = 0;
            foreach (var gid in glyphIds)
            {
                // In Aspose.Font a missing glyph is represented by a null reference
                if (gid == null)
                    missingGlyphCount++;
            }

            // Write report
            using (var writer = new StreamWriter(reportPath))
            {
                writer.WriteLine("=== Type‑1 (CFF) to TTF Conversion Report ===");
                writer.WriteLine($"Source CFF Font Name : {cffFont.FontName}");
                writer.WriteLine($"Converted TTF Font Name : {ttf.FontName}");
                writer.WriteLine($"Number of Glyphs (TTF) : {ttf.NumGlyphs}");
                writer.WriteLine();
                writer.WriteLine("TTF Metrics:");
                writer.WriteLine($"  Ascender      : {metrics.Ascender}");
                writer.WriteLine($"  Descender     : {metrics.Descender}");
                writer.WriteLine($"  UnitsPerEM    : {metrics.UnitsPerEM}");
                writer.WriteLine($"  LineGap       : {metrics.LineGap}");
                writer.WriteLine();
                writer.WriteLine("Glyph Availability in Secondary Font:");
                writer.WriteLine($"  Sample text length          : {sampleText.Length}");
                writer.WriteLine($"  Glyphs found                : {glyphIds.Length - missingGlyphCount}");
                writer.WriteLine($"  Missing glyphs (unmapped)   : {missingGlyphCount}");
            }

            // Summary output
            Console.WriteLine($"Conversion completed. Report saved to: {reportPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
