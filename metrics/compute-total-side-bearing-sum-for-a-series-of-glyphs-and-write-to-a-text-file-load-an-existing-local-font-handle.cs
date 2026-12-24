using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;
using Aspose.Font.Ttf;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        string inputPath = "samples/Montserrat-Regular.cff";
        string outputPath = "output/sidebearing.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        try
        {
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            string text = "Hello World!";
            GlyphId[] glyphIds = font.GetGlyphsForText(text);
            double totalLeftSidebearing = 0.0;

            foreach (GlyphId gid in glyphIds)
            {
                Glyph glyph = font.GetGlyphById(gid);
                if (glyph == null)
                    continue;

                totalLeftSidebearing += glyph.LeftSidebearingX;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            File.WriteAllText(outputPath, $"Total left side bearing sum: {totalLeftSidebearing}");

            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) processed. Result written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
