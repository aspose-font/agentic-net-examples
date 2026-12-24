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
            string inputPath = "samples/Montserrat-Regular.ttf";
            string outputPath = "output/basic_latin_mapping.csv";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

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

            // Create CSV writer
            using (var writer = new StreamWriter(outputPath))
            {
                writer.WriteLine("Unicode,GlyphId");

                // Basic Latin range U+0020 .. U+007E
                for (int code = 0x20; code <= 0x7E; code++)
                {
                    GlyphId gid = font.Encoding.UnicodeToGid((uint)code);
                    string glyphIdStr;

                    if (gid == null)
                    {
                        glyphIdStr = "missing";
                    }
                    else
                    {
                        var uintId = gid.ToGlyphUInt32Id();
                        glyphIdStr = uintId.Value.ToString();
                    }

                    writer.WriteLine($"{code:X4},{glyphIdStr}");
                }
            }

            Console.WriteLine($"Generated mapping for {0x7E - 0x20 + 1} code points. Output: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
