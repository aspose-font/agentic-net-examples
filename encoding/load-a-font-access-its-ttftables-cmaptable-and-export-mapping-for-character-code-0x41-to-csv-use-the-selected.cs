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
        const string inputPath = "samples/Montserrat-Regular.ttf";
        const string outputPath = "output/mapping.csv";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            // Load the font
            var fileDef = new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath));
            var fontDef = new FontDefinition(FontType.TTF, fileDef);
            Font font = Font.Open(fontDef);

            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Cast to TtfFont to access TtfTables
            if (font is not TtfFont ttfFont)
            {
                Console.Error.WriteLine("Loaded font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            // Access the CMap table (selected native encoding is used via font.Encoding)
            const uint charCode = 0x41; // 'A'
            GlyphId glyphId = font.Encoding.UnicodeToGid(charCode);

            // Determine glyph identifier value (0 indicates .notdef)
            uint gidValue = glyphId?.ToGlyphUInt32Id().Value ?? 0;
            string gidString = gidValue == 0 ? "NotDef" : gidValue.ToString();

            // Write CSV
            using (var writer = new StreamWriter(outputPath))
            {
                writer.WriteLine("CharCode,GlyphId");
                writer.WriteLine($"0x{charCode:X},{gidString}");
            }

            // Summary
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - mapping saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
