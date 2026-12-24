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
            string inputPath = "samples/SourceCodePro-Regular.otf";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            var fd = new FontDefinition(FontType.OTF, new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fd);
            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            char character = 'A';
            GlyphId gid = font.Encoding.DecodeToGid(character);
            Glyph glyph = font.GetGlyphById(gid);
            if (glyph == null)
            {
                Console.Error.WriteLine($"Glyph for character '{character}' not found in font.");
                Environment.ExitCode = 1;
                return;
            }

            double widthY = glyph.WidthVectorY;

            string outputPath = "output/glyph_width.txt";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
            File.WriteAllText(outputPath, widthY.ToString());

            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - Glyph '{character}' WidthVectorY: {widthY} saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
