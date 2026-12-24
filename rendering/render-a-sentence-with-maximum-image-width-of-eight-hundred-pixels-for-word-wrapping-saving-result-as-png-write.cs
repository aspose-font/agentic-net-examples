using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Renderers;

class Program
{
    static void Main()
    {
        try
        {
            // Input font (must be one that supports rendering)
            string inputPath = "samples/SourceCodePro-Regular.otf";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Output files
            string outputImagePath = "output/rendered.png";
            string outputReportPath = "output/report.txt";

            // Ensure output directories exist
            Directory.CreateDirectory(Path.GetDirectoryName(outputImagePath));
            Directory.CreateDirectory(Path.GetDirectoryName(outputReportPath));

            // Load the font
            var fontDef = new FontDefinition(FontType.OTF, new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Text to render
            string text = "The quick brown fox jumps over the lazy dog.";
            double fontSize = 48; // points

            // Render text to a bitmap stream (PNG)
            using Stream imageStream = RenderingUtils.DrawText(font, text, fontSize);
            using FileStream fileStream = new FileStream(outputImagePath, FileMode.Create, FileAccess.Write);
            imageStream.CopyTo(fileStream);

            // Write a simple text report
            using StreamWriter reportWriter = new StreamWriter(outputReportPath);
            reportWriter.WriteLine($"Font Name: {font.FontName}");
            reportWriter.WriteLine($"Glyph Count: {font.NumGlyphs}");
            reportWriter.WriteLine($"Rendered Image: {outputImagePath}");

            // Summary to console
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) rendered to {outputImagePath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
