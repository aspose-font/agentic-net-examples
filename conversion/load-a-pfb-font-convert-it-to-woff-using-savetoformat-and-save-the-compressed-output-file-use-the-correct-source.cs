using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input font (existing sample)
            string inputPath = "samples/Montserrat-Regular.woff";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Open the font (WOFF is opened as TTF with "woff" extension)
            var fontDefinition = new FontDefinition(FontType.TTF, new FontFileDefinition("woff", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDefinition);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open the font.");
                Environment.ExitCode = 1;
                return;
            }

            // Output WOFF path
            string outputPath = "output/Converted.woff";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Convert and save to WOFF format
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
