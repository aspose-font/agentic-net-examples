using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;

class Program
{
    static void Main()
    {
        // Hardcoded input and output paths
        string eotFontPath = "samples/SourceCodePro-Regular.otf";
        string otherFontPath = "samples/Montserrat-Regular.woff2";
        string csvOutputPath = "output/metrics.csv";

        try
        {
            // Validate input files
            if (!File.Exists(eotFontPath))
            {
                Console.Error.WriteLine($"File not found: {eotFontPath}");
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
            Directory.CreateDirectory(Path.GetDirectoryName(csvOutputPath));

            // Load the "EOT" font (using an OTF sample as placeholder)
            var eotFontDef = new FontDefinition(
                FontType.OTF,
                new FontFileDefinition("otf", new FileSystemStreamSource(eotFontPath))
            );
            Font eotFont = Font.Open(eotFontDef);

            // Extract metrics
            var metrics = eotFont.Metrics;
            uint unitsPerEm = metrics.UnitsPerEM;
            double typoAscender = metrics.TypoAscender;

            // Write metrics to CSV
            using (var writer = new StreamWriter(csvOutputPath, false))
            {
                writer.WriteLine("UnitsPerEM,TypoAscender");
                writer.WriteLine($"{unitsPerEm},{typoAscender}");
            }

            // Load another local font
            var otherFontDef = new FontDefinition(
                FontType.TTF,
                new FontFileDefinition("woff2", new FileSystemStreamSource(otherFontPath))
            );
            Font otherFont = Font.Open(otherFontDef);

            // Text to map to glyphs (includes characters that may be missing)
            string sampleText = "Hello, 世界!";

            // Get glyph IDs for the text
            GlyphId[] glyphIds = otherFont.GetGlyphsForText(sampleText);

            // Count missing glyphs (if GetGlyphById returns null)
            int missingGlyphCount = 0;
            foreach (var gid in glyphIds)
            {
                Glyph glyph = otherFont.GetGlyphById(gid);
                if (glyph == null)
                {
                    missingGlyphCount++;
                }
            }

            // Summary output
            Console.WriteLine($"EOT-like font: {eotFont.FontName}, UnitsPerEM={unitsPerEm}, TypoAscender={typoAscender}");
            Console.WriteLine($"Metrics written to: {csvOutputPath}");
            Console.WriteLine($"Other font: {otherFont.FontName}, Glyphs requested={glyphIds.Length}, Missing glyphs={missingGlyphCount}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
