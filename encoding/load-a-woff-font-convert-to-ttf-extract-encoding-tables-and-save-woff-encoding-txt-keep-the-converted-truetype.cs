using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Ttf;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded paths
            string inputPath = "samples/Montserrat-Regular.woff";
            string outputPath = "output/woff_encoding.txt";

            // Input file existence check
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            // Load WOFF font as TTF using appropriate extension
            var fontDef = new FontDefinition(
                FontType.TTF,
                new FontFileDefinition("woff", new FileSystemStreamSource(inputPath))
            );

            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Convert to TrueType (TTF) format
            Font ttfFont = font.Convert(FontType.TTF);
            if (ttfFont == null)
            {
                Console.Error.WriteLine("Failed to convert font to TTF.");
                Environment.ExitCode = 1;
                return;
            }

            // Extract encoding information
            GlyphId[] allGlyphIds = ttfFont.GetAllGlyphIds();
            var lines = new string[allGlyphIds.Length];
            for (int i = 0; i < allGlyphIds.Length; i++)
            {
                GlyphId gid = allGlyphIds[i];
                uint unicode = ttfFont.Encoding.GidToUnicode(gid);
                if (unicode != 0)
                {
                    lines[i] = $"U+{unicode:X4} -> {gid}";
                }
                else
                {
                    lines[i] = $"GlyphId {gid} -> (no Unicode)";
                }
            }

            // Write encoding report
            File.WriteAllLines(outputPath, lines);

            // Summary output
            Console.WriteLine($"{ttfFont.FontName} ({ttfFont.NumGlyphs} glyphs)");
            Console.WriteLine($"Encoding report saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
