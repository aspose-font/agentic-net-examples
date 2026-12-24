using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        // Hard‑coded paths
        string inputPath = "samples/Montserrat-Regular.ttf";
        string outputPath = "output/mapping.csv";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            // Load the TrueType font
            var fontDef = new FontDefinition(
                FontType.TTF,
                new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath))
            );

            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Cast to TtfFont to access TtfTables (CMap table)
            if (font is not TtfFont ttfFont)
            {
                Console.Error.WriteLine("The loaded font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            // Prepare CSV writer
            using var writer = new StreamWriter(outputPath);
            writer.WriteLine("UnicodeHex,GlyphId");

            int entries = 0;
            // Iterate over BMP Unicode range (0x0000‑0xFFFF)
            for (uint code = 0; code <= 0xFFFF; code++)
            {
                GlyphId gid = ttfFont.Encoding.UnicodeToGid(code);
                string glyphIdStr;

                if (gid == null)
                {
                    glyphIdStr = "null";
                }
                else
                {
                    // Convert to numeric ID
                    uint numericId = gid.ToGlyphUInt32Id().Value;
                    glyphIdStr = numericId == 0 ? "notdef" : numericId.ToString();
                }

                writer.WriteLine($"{code:X4},{glyphIdStr}");
                entries++;
            }

            writer.Flush();

            Console.WriteLine($"{ttfFont.FontName} ({ttfFont.NumGlyphs} glyphs) processed.");
            Console.WriteLine($"CSV mapping written to: {outputPath} ({entries} rows).");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
