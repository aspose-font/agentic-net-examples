using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

class Program
{
    static void Main()
    {
        try
        {
            const string inputPath = "samples/Montserrat-Regular.ttf";
            const string outputPath = "output/Montserrat-Regular-copy.ttf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the font using FontDefinition and FontFileDefinition
            var fileDef = new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath));
            var fontDef = new FontDefinition(FontType.TTF, fileDef);
            Font font = Font.Open(fontDef);

            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Save the font to a new TTF file
            font.Save(outputPath);

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
