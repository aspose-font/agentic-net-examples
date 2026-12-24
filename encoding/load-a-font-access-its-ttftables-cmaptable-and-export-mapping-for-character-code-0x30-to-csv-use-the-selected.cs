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
        try
        {
            // Hard‑coded input and output paths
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

            // Load the font using a FontDefinition appropriate for TTF
            var fontDef = new FontDefinition(FontType.TTF, "ttf", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Cast to TtfFont to access TtfTables
            if (font is not TtfFont ttfFont)
            {
                Console.Error.WriteLine($"Font is not a TrueType font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Access the CMap table (selected native encoding is used by the Encoding property)
            // Character code 0x30 (Unicode for '0')
            uint charCode = 0x30;
            GlyphId glyphId = font.Encoding.DecodeToGid(charCode);

            string glyphIdString;
            if (glyphId == null)
            {
                glyphIdString = "notdef";
            }
            else
            {
                // Convert to numeric glyph identifier
                var uintId = glyphId.ToGlyphUInt32Id().Value;
                glyphIdString = uintId.ToString();
            }

            // Write CSV
            using (var writer = new StreamWriter(outputPath))
            {
                writer.WriteLine("CharCode,GlyphId");
                writer.WriteLine($"0x{charCode:X},{glyphIdString}");
            }

            // Summary output
            Console.WriteLine($"Processed '{inputPath}': char 0x{charCode:X} -> glyph ID {glyphIdString}");
            Console.WriteLine($"CSV mapping saved to '{outputPath}'");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
