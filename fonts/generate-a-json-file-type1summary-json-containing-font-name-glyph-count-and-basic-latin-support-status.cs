using System;
using System.IO;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        const string inputPath = "samples/Montserrat-Regular.cff";
        const string outputPath = "output/Type1Summary.json";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            string fontName = font.FontName;
            int glyphCount = font.NumGlyphs;

            bool basicLatinSupported = true;
            for (uint code = 0x20; code <= 0x7E; code++)
            {
                GlyphId gid = font.Encoding.UnicodeToGid(code);
                if (gid == 0)
                {
                    basicLatinSupported = false;
                    break;
                }
            }

            var summary = new
            {
                FontName = fontName,
                GlyphCount = glyphCount,
                BasicLatinSupported = basicLatinSupported
            };

            string json = JsonSerializer.Serialize(summary, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(outputPath, json);

            Console.WriteLine($"Processed font \"{fontName}\" ({glyphCount} glyphs). Basic Latin support: {basicLatinSupported}. JSON saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
