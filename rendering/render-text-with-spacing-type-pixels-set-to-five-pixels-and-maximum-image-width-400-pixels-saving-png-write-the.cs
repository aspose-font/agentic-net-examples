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
            // Default input and output paths
            string inputPath = "samples/SourceCodePro-Regular.otf";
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

            // Load the font
            var fontDef = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Render text to an image stream
            string text = "Hello, Aspose!";
            double fontSize = 48; // points
            using Stream imageStream = RenderingUtils.DrawText(font, text, fontSize);
            if (imageStream == null)
            {
                Console.Error.WriteLine("Rendering failed: returned null stream.");
                Environment.ExitCode = 1;
                return;
            }

            // Save the image to file
            using (FileStream file = File.Create(outputPath))
            {
                imageStream.CopyTo(file);
            }

            // Summary output
            Console.WriteLine($"Rendered text to {outputPath} using font \"{font.FontName}\" ({font.NumGlyphs} glyphs).");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
