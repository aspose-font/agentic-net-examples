using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

class Program
{
    static void Main()
    {
        // Hardcoded input and output paths
        string inputPath = "samples/Montserrat-Regular.cff";
        string outputPath = "output/font_report.txt";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            // Define FontDefinition for a CFF font using FileSystemStreamSource
            var fontDef = new FontDefinition(
                FontType.CFF,
                "cff",
                new FileSystemStreamSource(inputPath)
            );

            // Open the font
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open the font.");
                Environment.ExitCode = 1;
                return;
            }

            // Generate report of properties
            string report = $"FontName: {font.FontName}{Environment.NewLine}" +
                            $"FontFamily: {font.FontFamily}{Environment.NewLine}" +
                            $"NumGlyphs: {font.NumGlyphs}{Environment.NewLine}" +
                            $"FontStyle: {font.FontStyle}{Environment.NewLine}" +
                            $"FontType: {font.FontType}{Environment.NewLine}" +
                            $"PostscriptNames: {font.PostscriptNames}{Environment.NewLine}";

            // Write report to output file
            File.WriteAllText(outputPath, report);

            // Print summary to console
            Console.WriteLine($"Font report written to: {outputPath}");
            Console.WriteLine(report);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
