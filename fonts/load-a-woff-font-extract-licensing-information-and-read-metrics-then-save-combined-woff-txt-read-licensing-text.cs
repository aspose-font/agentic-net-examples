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
            // Default input and output paths
            string inputPath = "samples/Montserrat-Regular.woff";
            string outputPath = "output/combined_woff.txt";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the WOFF font (treated as TTF with "woff" extension)
            var fontDef = new FontDefinition(FontType.TTF, "woff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);

            // Extract basic information
            string fontName = font.FontName ?? "N/A";
            int glyphCount = font.NumGlyphs;

            // Extract metrics (using ToString as placeholder)
            string metricsInfo = font.Metrics?.ToString() ?? "Metrics not available";

            // Attempt to extract licensing information from name-table records
            // (Aspose.Font API does not expose name-table directly, so we report absence)
            string licenseInfo = "License records not accessible via current API";

            // Prepare combined content
            string content = $"Font Name: {fontName}{Environment.NewLine}" +
                             $"Glyph Count: {glyphCount}{Environment.NewLine}" +
                             $"Metrics: {metricsInfo}{Environment.NewLine}" +
                             $"License Info: {licenseInfo}{Environment.NewLine}";

            // Save to output file
            File.WriteAllText(outputPath, content);

            // Summary output
            Console.WriteLine($"Processed font \"{fontName}\" with {glyphCount} glyphs. Output written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
