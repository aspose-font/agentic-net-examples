using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Cff;

class Program
{
    static void Main()
    {
        try
        {
            // Input CFF font path (hard‑coded)
            string inputPath = "samples/Montserrat-Regular.cff";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Output CSV path (hard‑coded)
            string outputPath = "output/metrics.csv";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the CFF font using FileInfo and FontDefinition
            var fileInfo = new FileInfo(inputPath);
            var fontFileDef = new FontFileDefinition(fileInfo);
            var fontDef = new FontDefinition(FontType.CFF, fontFileDef);
            Font baseFont = Font.Open(fontDef);
            var cffFont = baseFont as CffFont;
            if (cffFont == null)
            {
                Console.Error.WriteLine("Failed to cast loaded font to CffFont.");
                Environment.ExitCode = 1;
                return;
            }

            // Access metrics
            var metrics = cffFont.Metrics as CffFontMetrics;
            if (metrics == null)
            {
                Console.Error.WriteLine("Failed to obtain CffFontMetrics.");
                Environment.ExitCode = 1;
                return;
            }

            // Get encoding (CffEncoding) for Unicode to GID conversion
            var cffEncoding = cffFont.Encoding as CffEncoding;
            if (cffEncoding == null)
            {
                Console.Error.WriteLine("Failed to obtain CffEncoding.");
                Environment.ExitCode = 1;
                return;
            }

            // Get all glyph IDs
            GlyphId[] allGlyphIds = cffFont.GetAllGlyphIds();

            using (var writer = new StreamWriter(outputPath))
            {
                // Write header for glyph metrics
                writer.WriteLine("GlyphId,Width");

                // Write each glyph's width
                foreach (var gid in allGlyphIds)
                {
                    double width = metrics.GetGlyphWidth(gid);
                    writer.WriteLine($"{gid},{width}");
                }

                // Blank line before kerning section
                writer.WriteLine();
                writer.WriteLine("Pair,Kerning");

                // Define some character pairs to query kerning
                string[] pairs = new[] { "AV", "To", "WA", "Yo" };
                foreach (var pair in pairs)
                {
                    if (pair.Length != 2) continue;

                    uint char1 = pair[0];
                    uint char2 = pair[1];

                    GlyphId gid1 = cffEncoding.UnicodeToGid(char1);
                    GlyphId gid2 = cffEncoding.UnicodeToGid(char2);

                    double kerning = 0;
                    if (gid1 != null && gid2 != null)
                    {
                        kerning = cffFont.Metrics.GetKerningValue(gid1, gid2);
                    }

                    writer.WriteLine($"{pair},{kerning}");
                }
            }

            // Summary output
            Console.WriteLine($"{cffFont.FontName} ({cffFont.NumGlyphs} glyphs) metrics saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
