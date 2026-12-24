using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Cff;
using Aspose.Font.TtfHelpers;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded paths
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/kerning.csv";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Create FontDefinition for CFF
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));

            // Open the font
            Font font = Font.Open(fontDef);
            var cffFont = font as CffFont;
            if (cffFont == null)
            {
                Console.Error.WriteLine("Failed to load CFF font.");
                Environment.ExitCode = 1;
                return;
            }

            // Pairs of characters to query kerning for
            string[] pairs = new string[] { "AV", "To", "WA", "AA" };

            using (var writer = new StreamWriter(outputPath))
            {
                writer.WriteLine("Pair,KerningValue");
                foreach (var pair in pairs)
                {
                    if (pair.Length != 2)
                    {
                        // Skip invalid pair definitions
                        continue;
                    }

                    uint code1 = pair[0];
                    uint code2 = pair[1];

                    GlyphId gid1 = cffFont.Encoding.UnicodeToGid(code1);
                    GlyphId gid2 = cffFont.Encoding.UnicodeToGid(code2);

                    if (gid1 == null || gid2 == null)
                    {
                        // Missing glyph – record as empty value
                        writer.WriteLine($"{pair},");
                        continue;
                    }

                    double kerning = cffFont.Metrics.GetKerningValue(gid1, gid2);
                    writer.WriteLine($"{pair},{kerning}");
                }
            }

            Console.WriteLine($"Kerning extraction completed. Output saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
