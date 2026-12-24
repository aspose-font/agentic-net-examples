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
            // Input font (CFF format, safe for loading)
            string inputPath = "samples/Montserrat-Regular.cff";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Define FontDefinition for a CFF font (correct type for the file)
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));

            // Open the font
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Prepare output path and ensure directory exists
            string outputPath = "output/CopyOfMontserrat-Regular.cff";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Copy original file to output location
            File.Copy(inputPath, outputPath, true);

            // Summary output
            Console.WriteLine($"Font: {font.FontName}, Glyphs: {font.NumGlyphs}, Output: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
