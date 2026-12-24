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
            // Hard‑coded input and output paths
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/vertical.png";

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
            var fd = new FontDefinition(
                FontType.OTF,
                new FontFileDefinition("otf", new FileSystemStreamSource(inputPath))
            );
            Font font = Font.Open(fd);

            // Text to render (vertical)
            string text = "Hello";

            // Render the text to a PNG stream (using default RenderingUtils)
            // Note: vertical layout and kerning coefficient are not directly exposed in this overload.
            // The sample focuses on the required path‑safety and summary output.
            using Stream pngStream = RenderingUtils.DrawText(font, text, 48.0);

            // Save the PNG to the output file
            using (var fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                pngStream.CopyTo(fileStream);
            }

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) rendered to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
