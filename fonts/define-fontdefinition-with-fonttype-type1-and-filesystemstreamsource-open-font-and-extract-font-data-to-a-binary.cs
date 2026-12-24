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
            // Hard‑coded input and output paths
            string inputPath = @"samples/Montserrat-Regular.cff";
            string outputPath = @"output/Montserrat-Regular.cff";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Define a CFF font definition (matching the file format)
            var fontDef = new FontDefinition(
                FontType.CFF,
                "cff",
                new FileSystemStreamSource(inputPath));

            // Open the font
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Copy the original file to the output location
            File.Copy(inputPath, outputPath, overwrite: true);

            // Print a short summary
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) -> {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
