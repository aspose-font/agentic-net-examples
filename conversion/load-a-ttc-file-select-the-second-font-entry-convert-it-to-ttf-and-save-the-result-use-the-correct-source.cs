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
        const string inputPath = "samples/Montserrat-Regular.cff";
        const string outputPath = "output/converted.ttf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var fontFileDef = new FontFileDefinition("cff", new FileSystemStreamSource(inputPath));
            var fontDef = new FontDefinition(FontType.CFF, fontFileDef);
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open the font.");
                Environment.ExitCode = 1;
                return;
            }

            Font converted = font.Convert(FontType.TTF);
            if (converted == null)
            {
                Console.Error.WriteLine("Font conversion failed.");
                Environment.ExitCode = 1;
                return;
            }

            using (FileStream outStream = File.Create(outputPath))
            {
                converted.SaveToFormat(outStream, FontSavingFormats.TTF);
            }

            Console.WriteLine($"Converted font saved to: {outputPath}");
            Console.WriteLine($"Font name: {converted.FontName}, Glyph count: {converted.NumGlyphs}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
