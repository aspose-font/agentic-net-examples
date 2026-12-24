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
            // Hardcoded input and output paths
            string inputPath = "samples/Montserrat-Regular.ttf";
            string outputPath = "output/lineheight.txt";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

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

            // Compute line height ratio (Ascender / UnitsPerEM)
            double ascender = font.Metrics.TypoAscender;
            double unitsPerEm = font.Metrics.UnitsPerEM;
            double ratio = ascender / unitsPerEm;

            // Write results to the output text file
            string content = $"Font: {font.FontName}{Environment.NewLine}" +
                             $"Glyphs: {font.NumGlyphs}{Environment.NewLine}" +
                             $"Ascender: {ascender}{Environment.NewLine}" +
                             $"UnitsPerEM: {unitsPerEm}{Environment.NewLine}" +
                             $"LineHeightRatio: {ratio}";
            File.WriteAllText(outputPath, content);

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - Ratio saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
