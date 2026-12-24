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
        try
        {
            // Hardcoded input and output paths
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/AscentRatioType1.txt";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the Type1 (CFF) font
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);

            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Retrieve metrics
            var metrics = font.Metrics;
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
            File.WriteAllText(outputPath, ratio.ToString("F6"));

            // Summary output
            Console.WriteLine($"Ascent ratio (Ascender/UnitsPerEM): {ratio:F6}");
            Console.WriteLine($"Result written to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
