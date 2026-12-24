using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

class Program
{
    static void Main()
    {
        const string inputPath = "samples/Montserrat-Regular.cff";
        const string outputPath = "output/font_report.txt";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var fileDef = new FontFileDefinition("cff", new FileSystemStreamSource(inputPath));
            var fontDef = new FontDefinition(FontType.CFF, fileDef);

            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open the font.");
                Environment.ExitCode = 1;
                return;
            }

            string report = $"Font Type: {font.FontType}{Environment.NewLine}" +
                            $"Font Name: {font.FontName}{Environment.NewLine}" +
                            $"Glyph Count: {font.NumGlyphs}{Environment.NewLine}" +
                            $"Report Path: {outputPath}{Environment.NewLine}";

            File.WriteAllText(outputPath, report);

            Console.WriteLine($"Loaded font \"{font.FontName}\" ({font.FontType}) with {font.NumGlyphs} glyphs.");
            Console.WriteLine($"Report written to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
