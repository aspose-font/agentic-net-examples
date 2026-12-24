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
            // Hardcoded input and output paths
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/type1_vector.svg";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load a CFF font (no genuine Type1 font available in samples)
            var fontDef = new FontDefinition(
                FontType.CFF,
                "cff",
                new FileSystemStreamSource(inputPath)
            );

            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open the font.");
                Environment.ExitCode = 1;
                return;
            }

            // Save as SVG
            using (FileStream outStream = File.Create(outputPath))
            {
                font.SaveToFormat(outStream, FontSavingFormats.SVG);
            }

            // Summary
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) converted to SVG at {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
