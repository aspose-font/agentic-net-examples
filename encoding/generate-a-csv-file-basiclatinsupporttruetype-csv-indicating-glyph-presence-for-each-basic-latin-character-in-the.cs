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
        const string inputPath = "samples/Montserrat-Regular.ttf";
        const string outputPath = "output/BasicLatinSupportTrueType.csv";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        try
        {
            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

            // Load the TrueType font
            var fontDef = new FontDefinition(FontType.TTF,
                new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);

            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Cast to TtfFont to access TTF‑specific tables if needed
            var ttfFont = font as TtfFont;
            if (ttfFont == null)
            {
                Console.Error.WriteLine("The loaded font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            // Prepare CSV
            using var writer = new StreamWriter(outputPath);
            writer.WriteLine("Character,Unicode,Present,GlyphId");

            // Iterate over Basic Latin range U+0020 .. U+007E
            for (int code = 0x20; code <= 0x7E; code++)
            {
                char ch = (char)code;
                GlyphId gid = null;
                bool present = false;
                uint gidValue = 0;

                if (font.Encoding != null)
                {
                    gid = font.Encoding.UnicodeToGid((uint)code);
                }

                if (gid != null)
                {
                    var uintId = gid.ToGlyphUInt32Id();
                    gidValue = uintId.Value;
                    present = gidValue != 0;
                }

                writer.WriteLine($"{ch},{code},{present},{gidValue}");
            }

            writer.Flush();

            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) processed. CSV saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
