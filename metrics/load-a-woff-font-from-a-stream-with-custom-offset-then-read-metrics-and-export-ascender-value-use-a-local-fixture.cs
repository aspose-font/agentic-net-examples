using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

class Program
{
    static void Main()
    {
        string inputPath = "samples/Montserrat-Regular.woff";
        string outputPath = "output/ascender.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            var streamSource = new FileSystemStreamSource(inputPath);
            var fileDef = new FontFileDefinition("woff", streamSource);
            var fontDef = new FontDefinition(FontType.TTF, fileDef);
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open the font.");
                Environment.ExitCode = 1;
                return;
            }

            var metrics = font.Metrics;
            if (metrics == null)
            {
                Console.Error.WriteLine("Font metrics are unavailable.");
                Environment.ExitCode = 1;
                return;
            }

            var ascender = metrics.Ascender;
            File.WriteAllText(outputPath, ascender.ToString());

            Console.WriteLine($"{font.FontName} (Ascender: {ascender}) saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
