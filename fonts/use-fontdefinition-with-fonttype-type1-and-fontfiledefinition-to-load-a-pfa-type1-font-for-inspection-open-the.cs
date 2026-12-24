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

            // Load the CFF font using correct FontDefinition overload
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);

            // Verify font was loaded
            if (font == null)
            {
                Console.Error.WriteLine("Failed to load the font.");
                Environment.ExitCode = 1;
                return;
            }

            // Build report content
            string report = $"Font Name: {font.FontName}{Environment.NewLine}" +
                            $"Font Type: {font.FontType}{Environment.NewLine}" +
                            $"Glyph Count: {font.NumGlyphs}{Environment.NewLine}" +
                            $"Font Family: {font.FontFamily}{Environment.NewLine}" +
                            $"Style: {font.Style}{Environment.NewLine}";

            // Save report to file
            File.WriteAllText(outputPath, report);

            // Print summary
            Console.WriteLine($"Loaded font \"{font.FontName}\" ({font.NumGlyphs} glyphs). Report saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
