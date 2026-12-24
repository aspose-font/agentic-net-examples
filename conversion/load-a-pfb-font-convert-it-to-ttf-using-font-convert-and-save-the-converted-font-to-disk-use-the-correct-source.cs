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
            // Input and output paths (hard‑coded)
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/Montserrat-Regular.ttf";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the CFF font (treated as a Type1‑like source)
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Convert to TrueType (TTF)
            Font converted = font.Convert(FontType.TTF);
            if (converted == null)
            {
                Console.Error.WriteLine("Font conversion failed.");
                Environment.ExitCode = 1;
                return;
            }

            // Save the converted font using the explicit format enum
            using (FileStream outStream = File.Create(outputPath))
            {
                converted.SaveToFormat(outStream, FontSavingFormats.TTF);
            }

            // Summary output
            Console.WriteLine($"{converted.FontName} ({converted.NumGlyphs} glyphs) saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
