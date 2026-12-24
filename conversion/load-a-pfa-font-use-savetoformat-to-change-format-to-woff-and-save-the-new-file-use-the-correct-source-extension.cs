using Aspose.Font;
using Aspose.Font.Sources;
using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input CFF font (used as a Type1-like source)
            string inputPath = "samples/Montserrat-Regular.cff";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Open the font
            var fontDefinition = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDefinition);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Output WOFF path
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
