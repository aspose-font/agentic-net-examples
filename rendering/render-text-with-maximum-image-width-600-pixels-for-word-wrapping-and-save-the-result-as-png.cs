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
            string outputPath = "output/result.png";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

            // Open the font
            var fontDef = new FontDefinition(FontType.OTF, new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Text to render
            string text = "Hello Aspose Font Rendering! This is a sample text that should wrap within six hundred pixels width.";
            double fontSize = 48; // Adjust as needed to keep width <= 600px

            // Render text to an image stream
            using Stream imageStream = RenderingUtils.DrawText(font, text, fontSize);

            // Save the image to file
            using FileStream fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write);
            imageStream.CopyTo(fileStream);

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
