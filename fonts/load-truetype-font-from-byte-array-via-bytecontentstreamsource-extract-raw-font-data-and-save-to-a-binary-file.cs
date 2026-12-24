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
            string outputPath = "output/Montserrat-Regular-copy.ttf";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Read the font file into a byte array
            byte[] fontBytes = File.ReadAllBytes(inputPath);

            // Create a ByteContentStreamSource from the byte array
            ByteContentStreamSource streamSource = new ByteContentStreamSource(fontBytes);

            // Define the font using the correct type and extension
            FontDefinition fontDef = new FontDefinition(FontType.TTF, "ttf", streamSource);

            // Open the font
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open the font.");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure the output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Save the raw font data to the output file
            File.WriteAllBytes(outputPath, fontBytes);

            // Print a short summary
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
