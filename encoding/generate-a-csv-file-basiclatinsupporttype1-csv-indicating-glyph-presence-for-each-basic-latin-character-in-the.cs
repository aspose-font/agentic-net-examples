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
            // Hard‑coded input and output paths
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/BasicLatinSupportType1.csv";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the CFF font (used for rendering; no Type1 sample available)
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            if (font.Encoding == null)
            {
                Console.Error.WriteLine("Font encoding is null.");
                Environment.ExitCode = 1;
                return;
            }

            int totalChars = 0;
            int presentCount = 0;

            using (var writer = new StreamWriter(outputPath, false))
            {
                // CSV header
                writer.WriteLine("Character,CodePoint,Present,GlyphId");

                // Basic Latin range U+0020 .. U+007E
                for (int code = 0x20; code <= 0x7E; code++)
                {
                    totalChars++;
                    uint unicode = (uint)code;
                    GlyphId gid = font.Encoding.UnicodeToGid(unicode);
                    bool present = gid != null;
                    if (present) presentCount++;

                    string glyphIdStr = present ? gid.ToString() : "";
                    string line = $"{(char)code},{code},{(present ? "Yes" : "No")},{glyphIdStr}";
                    writer.WriteLine(line);
                }
            }

            Console.WriteLine($"Processed font \"{font.FontName}\" ({font.NumGlyphs} glyphs).");
            Console.WriteLine($"CSV written to \"{outputPath}\". {presentCount}/{totalChars} basic Latin characters have glyphs.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
