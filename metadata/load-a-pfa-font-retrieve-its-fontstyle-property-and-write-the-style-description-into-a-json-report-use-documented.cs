using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

class Program
{
    static void Main()
    {
        // Hardcoded input and output paths
        string inputPath = "samples/SourceCodePro-Regular.otf";
        string outputPath = "output/report.json";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

        try
        {
            // Load the OTF font (no Type1 sample available)
            var fontDef = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open the font.");
                Environment.ExitCode = 1;
                return;
            }

            // Retrieve the FontStyle property
            string style = font.FontStyle.ToString();

            // Create JSON report
            string json = $"{{\"FontStyle\":\"{style}\"}}";

            // Write report to file
            File.WriteAllText(outputPath, json);

            // Summary output
            Console.WriteLine($"Font name: {font.FontName}");
            Console.WriteLine($"Font style: {style}");
            Console.WriteLine($"Report written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
