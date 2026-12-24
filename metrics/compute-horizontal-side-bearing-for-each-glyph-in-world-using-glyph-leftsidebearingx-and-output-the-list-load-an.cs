using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;
using Aspose.Font.Ttf;

class Program
{
    static void Main()
    {
        string inputPath = "samples/SourceCodePro-Regular.otf";
        string outputPath = "output/WorldSideBearings.txt";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the font
            var fontDef = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            string text = "World";
            GlyphId[] glyphIds = font.GetGlyphsForText(text);
            if (glyphIds == null || glyphIds.Length != text.Length)
            {
                Console.Error.WriteLine("Unable to retrieve glyph IDs for the text.");
                Environment.ExitCode = 1;
                return;
            }

            using (var writer = new StreamWriter(outputPath))
            {
                for (int i = 0; i < text.Length; i++)
                {
                    GlyphId gid = glyphIds[i];
                    Glyph glyph = font.GetGlyphById(gid);
                    if (glyph == null)
                    {
                        writer.WriteLine($"{text[i]}: missing glyph");
                        continue;
                    }

                    double leftSideBearing = glyph.LeftSidebearingX;
                    writer.WriteLine($"{text[i]}: {leftSideBearing}");
                }
            }

            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) processed. Output written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
