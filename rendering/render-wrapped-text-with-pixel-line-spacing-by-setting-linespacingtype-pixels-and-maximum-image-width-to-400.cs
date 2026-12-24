using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Renderers;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/render_report.txt";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the font
            var fd = new FontDefinition(FontType.CFF, new FontFileDefinition("cff", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fd);

            // Prepare text to render
            string text = "Hello World! This is a test of wrapped text rendering using Aspose.Font. The text should be wrapped to fit within a maximum width of 400 pixels.";
            double fontSize = 24.0; // points

            // Render text to a bitmap stream
            Stream imageStream = RenderingUtils.DrawText(font, text, fontSize);

            long imageSize = imageStream?.Length ?? 0;
            imageStream?.Dispose();

            // Write report
            using (var writer = new StreamWriter(outputPath))
            {
                writer.WriteLine($"Font Name: {font.FontName}");
                writer.WriteLine($"Glyph Count: {font.NumGlyphs}");
                writer.WriteLine($"Rendered Text Length: {text.Length} characters");
                writer.WriteLine($"Font Size (points): {fontSize}");
                writer.WriteLine($"Rendered Image Stream Size (bytes): {imageSize}");
                writer.WriteLine($"Report written to: {outputPath}");
            }

            // Summary to console
            Console.WriteLine($"Processed font \"{font.FontName}\" ({font.NumGlyphs} glyphs). Report saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
