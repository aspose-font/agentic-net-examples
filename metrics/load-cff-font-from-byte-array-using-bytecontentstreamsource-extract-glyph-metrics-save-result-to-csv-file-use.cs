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
            // Hard‑coded input and output paths
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/metrics.csv";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load font from byte array using ByteContentStreamSource
            byte[] fontData = File.ReadAllBytes(inputPath);
            var byteSource = new ByteContentStreamSource(fontData);
            var fontDef = new FontDefinition(FontType.CFF, "cff", byteSource);
            Font font = Font.Open(fontDef);

            // Cast to CffFont to access CFF‑specific members
            var cffFont = (CffFont)font;
            var metrics = (CffFontMetrics)cffFont.Metrics;

            // Characters to examine
            char[] characters = new char[] { 'A', 'V', 'C', 'W', 'a', 'v' };

            // Prepare CSV content
            using var writer = new StreamWriter(outputPath);
            writer.WriteLine("Character,GlyphId,Width");

            int processedCount = 0;
            foreach (char ch in characters)
            {
                GlyphId gid = cffFont.Encoding.UnicodeToGid((uint)ch);
                if (gid == null)
                {
                    // Glyph not present – skip but note in console
                    Console.Error.WriteLine($"Missing glyph for character: {ch}");
                    continue;
                }

                double width = metrics.GetGlyphWidth(gid);
                writer.WriteLine($"{ch},{gid},{width}");
                processedCount++;
            }

            // Kerning pairs to query
            var kerningPairs = new (char left, char right)[]
            {
                ('A','V'), ('A','C'), ('V','A'), ('W','a'), ('a','v')
            };

            writer.WriteLine(); // blank line before kerning section
            writer.WriteLine("LeftChar,RightChar,Kerning");

            foreach (var (left, right) in kerningPairs)
            {
                GlyphId leftGid = cffFont.Encoding.UnicodeToGid((uint)left);
                GlyphId rightGid = cffFont.Encoding.UnicodeToGid((uint)right);

                if (leftGid == null || rightGid == null)
                {
                    Console.Error.WriteLine($"Missing glyph for kerning pair: {left}-{right}");
                    continue;
                }

                double kerning = cffFont.Metrics.GetKerningValue(leftGid, rightGid);
                writer.WriteLine($"{left},{right},{kerning}");
            }

            // Summary
            Console.WriteLine($"{cffFont.FontName} ({cffFont.NumGlyphs} glyphs) – processed {processedCount} glyphs. CSV saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
