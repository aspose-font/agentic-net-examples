using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;
using Aspose.Font.Ttf;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        const string inputPath = "samples/Montserrat-Regular.ttf";
        const string outputPath = "output/AscentRatioTrueType.txt";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the TrueType font
            var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Retrieve metrics
            var metrics = font.Metrics;
            if (metrics == null)
            {
                Console.Error.WriteLine("Font metrics not available.");
                Environment.ExitCode = 1;
                return;
            }

            double ascender = metrics.Ascender;
            double unitsPerEm = metrics.UnitsPerEM;
            if (unitsPerEm == 0)
            {
                Console.Error.WriteLine("UnitsPerEM is zero, cannot compute ratio.");
                Environment.ExitCode = 1;
                return;
            }

            double ratio = ascender / unitsPerEm;

            // Write result to file
            string content = ratio.ToString("F6");
            File.WriteAllText(outputPath, content);

            // Summary
            Console.WriteLine($"{font.FontName} ascent ratio: {ratio:F6}");
            Console.WriteLine($"Result written to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
