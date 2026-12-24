using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        const string inputPath = "samples/Montserrat-Regular.cff";
        const string outputPath = "output/GlyphIdByUnicodeType1.csv";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        try
        {
            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the CFF font (used as the Type1 source)
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Prepare CSV writer
            using var writer = new StreamWriter(outputPath);
            writer.WriteLine("Unicode,GlyphId");

            const int maxCode = 0xFFFF; // BMP range
            for (uint code = 0; code <= maxCode; code++)
            {
                GlyphId gid = font.Encoding.UnicodeToGid(code);
                string glyphIdStr = gid != null ? gid.ToString() : "notdef";
                writer.WriteLine($"U+{code:X4},{glyphIdStr}");
            }

            Console.WriteLine($"Processed {maxCode + 1} Unicode code points. CSV written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
