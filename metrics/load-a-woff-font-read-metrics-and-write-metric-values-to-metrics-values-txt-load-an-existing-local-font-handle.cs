using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        try
        {
            // ---------- Part 1: Load WOFF font and write metrics ----------
            string woffInputPath = "samples/Montserrat-Regular.woff";
            if (!File.Exists(woffInputPath))
            {
                Console.Error.WriteLine($"File not found: {woffInputPath}");
                Environment.ExitCode = 1;
                return;
            }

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

            var metrics = woffFont.Metrics;
            string metricsOutputPath = "output/metrics_values.txt";
            Directory.CreateDirectory(Path.GetDirectoryName(metricsOutputPath) ?? ".");
            using (var writer = new StreamWriter(metricsOutputPath, false))
            {
                writer.WriteLine($"FontName: {woffFont.FontName}");
                writer.WriteLine($"TypoAscender: {metrics.TypoAscender}");
                writer.WriteLine($"TypoDescender: {metrics.TypoDescender}");
                writer.WriteLine($"UnitsPerEM: {metrics.UnitsPerEM}");
            }

            Console.WriteLine($"WOFF metrics written to {metricsOutputPath}");

            // ---------- Part 2: Load CFF font, handle missing glyphs ----------
            string cffInputPath = "samples/Montserrat-Regular.cff";
            if (!File.Exists(cffInputPath))
            {
                Console.Error.WriteLine($"File not found: {cffInputPath}");
                Environment.ExitCode = 1;
                return;
            }

            var cffDef = new FontDefinition(
                FontType.CFF,
                "cff",
                new FileSystemStreamSource(cffInputPath)
            );

            Font cffFont = Font.Open(cffDef);
            if (cffFont == null)
            {
                Console.Error.WriteLine("Failed to open CFF font.");
                Environment.ExitCode = 1;
                return;
            }

            string sampleText = "Hello, World!";
            GlyphId[] glyphIds = cffFont.GetGlyphsForText(sampleText);
            if (glyphIds == null || glyphIds.Length == 0)
            {
                Console.WriteLine("No glyphs found for the sample text.");
            }
            else
            {
                Console.WriteLine($"Processing glyphs for text: \"{sampleText}\"");
                foreach (var gid in glyphIds)
                {
                    // Check for missing glyph (null returned)
                    Glyph glyph = cffFont.GetGlyphById(gid);
                    if (glyph == null)
                    {
                        Console.WriteLine($"Missing glyph for ID {gid}");
                        continue;
                    }

                    // Project plain values: glyph ID and Unicode code point
                    uint unicode = cffFont.Encoding.GidToUnicode(gid);
                    string unicodeChar = char.ConvertFromUtf32((int)unicode);
                    Console.WriteLine($"Glyph ID: {gid}, Unicode: U+{unicode:X4} ('{unicodeChar}')");
                }
            }

            // Summary
            Console.WriteLine($"Processed font \"{cffFont.FontName}\" with {cffFont.NumGlyphs} glyphs.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
