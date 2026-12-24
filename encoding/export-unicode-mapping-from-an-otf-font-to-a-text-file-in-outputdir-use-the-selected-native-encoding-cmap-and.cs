using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Glyphs;
using Aspose.Font.Sources;
using Aspose.Font.TtfHelpers;
using Aspose.Font.Ttf;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        // Hardcoded input and output paths
        string inputPath = "samples/SourceCodePro-Regular.otf";
        string outputPath = "output/UnicodeMapping.txt";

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
            // Open the font
            var fontDef = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Get all glyph IDs
            GlyphId[] glyphIds = font.GetAllGlyphIds();

            using (var writer = new StreamWriter(outputPath))
            {
                foreach (GlyphId gid in glyphIds)
                {
                    // Numeric glyph identifier
                    uint glyphNumericId = gid.ToGlyphUInt32Id().Value;

                    // Unicode code point (0 if not defined)
                    uint unicode = font.Encoding.GidToUnicode(gid);

                    if (unicode != 0)
                    {
                        writer.WriteLine($"{glyphNumericId}\tU+{unicode:X4}");
                    }
                    else
                    {
                        writer.WriteLine($"{glyphNumericId}\tnotdef");
                    }
                }
            }

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) mapping saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
