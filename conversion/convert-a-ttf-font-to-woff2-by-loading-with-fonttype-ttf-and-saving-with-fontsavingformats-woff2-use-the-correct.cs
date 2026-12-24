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
            string inputPath = "samples/Montserrat-Regular.ttf";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Open TTF font
            var fontDefinition = new FontDefinition(FontType.TTF, new FontFileDefinition(new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDefinition);

            // Prepare output
            string outputPath = "output/Montserrat-Regular.woff2";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
            using var outStream = File.Create(outputPath);

            // Convert and save to WOFF2
            font.SaveToFormat(outStream, FontSavingFormats.WOFF2);
            outStream.Flush();

            // Summary
            Console.WriteLine($"Converted {font.FontName} ({font.NumGlyphs} glyphs) to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
