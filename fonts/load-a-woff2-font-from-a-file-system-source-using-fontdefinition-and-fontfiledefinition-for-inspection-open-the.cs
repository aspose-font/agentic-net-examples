using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using System;
using System.IO;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        try
        {
            // Input and output paths (hard‑coded)
            string inputPath = "samples/Montserrat-Regular.woff2";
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

            // Load the WOFF2 font
            var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("woff2", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open the font.");
                Environment.ExitCode = 1;
                return;
            }

            // Build report
            string report = $"Font Name: {font.FontName}{Environment.NewLine}" +
                            $"Font Family: {font.FontFamily}{Environment.NewLine}" +
                            $"Font Type: {font.FontType}{Environment.NewLine}" +
                            $"Glyph Count: {font.NumGlyphs}{Environment.NewLine}" +
                            $"Style: {font.Style}{Environment.NewLine}";

            // Write report to file
            File.WriteAllText(outputPath, report);

            // Summary to console
            Console.WriteLine($"Loaded {font.FontName} ({font.NumGlyphs} glyphs), type {font.FontType}. Report saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
