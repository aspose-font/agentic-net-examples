using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;

class Program
{
    static void Main()
    {
        try
        {
            // Input TTC file (replace with an actual TTC file if available)
            string inputPath = "samples/Montserrat-Regular.ttf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Open the TTC (or single‑face) font definition
            var fontDefinition = new FontDefinition(
                FontType.TTF,
                new FontFileDefinition(new FileSystemStreamSource(inputPath)));

            Font font = Font.Open(fontDefinition);

            // Prepare output path
            string outputPath = "output/Montserrat-Regular.woff";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

            // Convert and save to WOFF
            using (FileStream outStream = File.Create(outputPath))
            {
                font.SaveToFormat(outStream, FontSavingFormats.WOFF);
            }

            // Summary
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
