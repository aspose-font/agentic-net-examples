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
            // Hard‑coded input and output paths
            string inputPath = "samples/Montserrat-Regular.ttf";
            string outputPath = "output/metrics.txt";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the font using a FontDefinition with the correct extension
            var fontDef = new FontDefinition(
                FontType.TTF,
                new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath))
            );

            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Calculate typographic height (TypoAscender - TypoDescender)
            double typoHeight = font.Metrics.TypoAscender - font.Metrics.TypoDescender;

            // Write metrics to the output file
            using (var writer = new StreamWriter(outputPath))
            {
                writer.WriteLine($"FontName: {font.FontName}");
                writer.WriteLine($"NumGlyphs: {font.NumGlyphs}");
                writer.WriteLine($"TypoAscender: {font.Metrics.TypoAscender}");
                writer.WriteLine($"TypoDescender: {font.Metrics.TypoDescender}");
                writer.WriteLine($"TypographicHeight: {typoHeight}");
            }

            // Summary output
            Console.WriteLine($"Processed font \"{font.FontName}\" ({font.NumGlyphs} glyphs).");
            Console.WriteLine($"Typographic height: {typoHeight}");
            Console.WriteLine($"Metrics saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
