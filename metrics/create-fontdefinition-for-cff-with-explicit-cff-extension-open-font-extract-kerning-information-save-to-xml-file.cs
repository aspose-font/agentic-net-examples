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
        // Hard‑coded paths
        string inputPath = "samples/Montserrat-Regular.cff";
        string outputPath = "output/kerning.xml";

        // Input file existence check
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
            // Create FontDefinition for CFF
            var fontDef = new FontDefinition(
                FontType.CFF,
                "cff",
                new FileSystemStreamSource(inputPath));

            // Open the font
            Font font = Font.Open(fontDef);
            var cffFont = font as CffFont;
            if (cffFont == null)
            {
                Console.Error.WriteLine("Failed to load CFF font.");
                Environment.ExitCode = 1;
                return;
            }

            // Character pairs to query kerning for
            var pairs = new (char left, char right)[]
            {
                ('A', 'V'),   // typical negative kerning
                ('A', 'C'),   // may be zero
                ('A', 'B')    // example pair
            };

            // Build simple XML
            using var writer = new StreamWriter(outputPath);
            writer.WriteLine("<Kerning>");

            foreach (var (leftChar, rightChar) in pairs)
            {
                uint leftCode = leftChar;
                uint rightCode = rightChar;

                GlyphId leftGid = cffFont.Encoding.UnicodeToGid(leftCode);
                GlyphId rightGid = cffFont.Encoding.UnicodeToGid(rightCode);

                // If either glyph is missing, skip the pair
                if (leftGid == null || rightGid == null)
                {
                    continue;
                }

                double kerningValue = cffFont.Metrics.GetKerningValue(leftGid, rightGid);

                // Preserve zero or negative values as they are
                writer.WriteLine($"  <Pair left=\"{leftChar}\" right=\"{rightChar}\" value=\"{kerningValue}\" />");
            }

            writer.WriteLine("</Kerning>");
            writer.Flush();

            // Summary output
            Console.WriteLine($"{cffFont.FontName} ({cffFont.NumGlyphs} glyphs) - kerning saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
