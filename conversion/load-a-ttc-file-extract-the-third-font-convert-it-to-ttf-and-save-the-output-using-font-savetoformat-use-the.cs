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
            // Input font (CFF) – safe for rendering and conversion
            string inputPath = "samples/Montserrat-Regular.cff";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Output path for the converted TTF font
            string outputPath = "output/Montserrat-Regular_converted.ttf";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

            // Load the CFF font using the correct file extension
            var fontDefinition = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDefinition);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open the font.");
                Environment.ExitCode = 1;
                return;
            }

            // Convert to TrueType (TTF)
            Font convertedFont = font.Convert(FontType.TTF);
            if (convertedFont == null)
            {
                Console.Error.WriteLine("Font conversion failed.");
                Environment.ExitCode = 1;
                return;
            }

            // Save the converted font using SaveToFormat
            using (FileStream outStream = File.Create(outputPath))
            {
                convertedFont.SaveToFormat(outStream, FontSavingFormats.TTF);
            }

            // Summary output
            Console.WriteLine($"Converted \"{font.FontName}\" ({font.NumGlyphs} glyphs) to TTF and saved at: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
