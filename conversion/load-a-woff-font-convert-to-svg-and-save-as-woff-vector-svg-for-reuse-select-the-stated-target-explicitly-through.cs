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
            string inputPath = "samples/Montserrat-Regular.woff";
            string outputPath = "output/woff_vector.svg";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the WOFF font
            var fontDef = new FontDefinition(FontType.TTF,
                new FontFileDefinition("woff", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);

            if (font == null)
            {
                Console.Error.WriteLine("Failed to open the font.");
                Environment.ExitCode = 1;
                return;
            }

            // Convert and save to SVG format
            using (FileStream outStream = File.Create(outputPath))
            {
                font.SaveToFormat(outStream, FontSavingFormats.SVG);
            }

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) converted to SVG at {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
