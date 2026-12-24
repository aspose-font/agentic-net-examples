using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        try
        {
            // Default input and output paths
            string inputPath = "samples/Montserrat-Regular.woff2";
            string outputPath = "output/UnicodeRanges.txt";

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
            var fontDef = new FontDefinition(
                FontType.TTF,
                new FontFileDefinition("woff2", new FileSystemStreamSource(inputPath))
            );

            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Gather advertised Unicode range bits from OS/2 table (if available)
            string advertisedRanges = "Unavailable";
            try
            {
                // Use dynamic to avoid compile‑time dependency on TtfFont specifics
                dynamic ttf = font;
                var os2 = ttf.OS2Table;
                if (os2 != null)
                {
                    uint r1 = os2.ULUnicodeRange1;
                    uint r2 = os2.ULUnicodeRange2;
                    uint r3 = os2.ULUnicodeRange3;
                    uint r4 = os2.ULUnicodeRange4;
                    advertisedRanges = $"0x{r1:X8} 0x{r2:X8} 0x{r3:X8} 0x{r4:X8}";
                }
            }
            catch
            {
                // Keep advertisedRanges as "Unavailable"
            }

            // Gather actual Unicode coverage from cmap via encoding
            var glyphIds = font.GetAllGlyphIds();
            var unicodeSet = new SortedSet<uint>();
            foreach (var gid in glyphIds)
            {
                try
                {
                    uint unicode = font.Encoding.GidToUnicode(gid);
                    if (unicode != 0)
                    {
                        unicodeSet.Add(unicode);
                    }
                }
                catch
                {
                    // Ignore glyphs that cannot be mapped
                }
            }

            // Build output text
            var lines = new List<string>
            {
                $"Font: {font.FontName} ({font.NumGlyphs} glyphs)",
                "",
                "Advertised Unicode Ranges (OS/2 ULUnicodeRange bits):",
                advertisedRanges,
                "",
                "Actual Unicode coverage (cmap):"
            };

            foreach (var code in unicodeSet)
            {
                lines.Add($"U+{code:X4}");
            }

            // Write to file
            File.WriteAllLines(outputPath, lines);

            // Summary
            Console.WriteLine($"Processed font \"{font.FontName}\" with {font.NumGlyphs} glyphs. Output written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
