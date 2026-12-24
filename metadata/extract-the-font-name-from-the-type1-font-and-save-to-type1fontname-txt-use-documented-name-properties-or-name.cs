using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;

class Program
{
    static void Main()
    {
        // Hardcoded input and output paths
        string inputPath = "samples/Montserrat-Regular.ttf";
        string outputPath = "output/Type1FontName.txt";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

        try
        {
            // Load the font
            var fontDef = new FontDefinition(
                FontType.TTF,
                new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath))
            );
            Font font = Font.Open(fontDef);

            // Extract the font name
            string fontName = font.FontName ?? "(no name)";

            // Save the name to a text file
            File.WriteAllText(outputPath, fontName);

            // Summary output
            Console.WriteLine($"Extracted font name: {fontName}");
            Console.WriteLine($"Saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
