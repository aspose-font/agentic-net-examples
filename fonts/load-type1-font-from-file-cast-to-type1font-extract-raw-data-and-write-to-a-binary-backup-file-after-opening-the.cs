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
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/Montserrat-Regular-backup.cff";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the CFF font (as Type1 is not available in the sample set)
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open the font.");
                Environment.ExitCode = 1;
                return;
            }

            // Backup raw font data
            byte[] rawData = File.ReadAllBytes(inputPath);
            File.WriteAllBytes(outputPath, rawData);

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) backed up to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
