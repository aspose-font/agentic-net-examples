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
            // Hardcoded input and output paths
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/rendered.png";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the CFF font
            var fontDef = new FontDefinition(
                FontType.CFF,
                "cff",
                new FileSystemStreamSource(inputPath)
            );

            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Sample text to render
            string text = "Hello, Aspose!";
            double fontSize = 48.0;

            // Render text to a stream (PNG image)
            using Stream imageStream = RenderingUtils.DrawText(font, text, fontSize);
            if (imageStream == null)
            {
                Console.Error.WriteLine("Rendering failed: returned null stream.");
                Environment.ExitCode = 1;
                return;
            }

            // Save the PNG image
            using (var fileStream = File.Create(outputPath))
            {
                imageStream.CopyTo(fileStream);
            }

            // Summary output
            Console.WriteLine($"Rendered \"{text}\" to {outputPath} using font \"{font.FontName}\" ({font.NumGlyphs} glyphs).");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
