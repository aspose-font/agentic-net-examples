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
            string outputPath = "output/paragraph.png";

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
            var fileDef = new FontFileDefinition("cff", new FileSystemStreamSource(inputPath));
            var fontDef = new FontDefinition(FontType.CFF, fileDef);
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Text to render
            string text = "Lorem ipsum dolor sit amet, consectetur adipiscing elit. " +
                          "Sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. " +
                          "Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat.";

            // Rendering parameters
            double fontSize = 24.0; // points
            // Convert 20 pixels to points assuming 96 DPI: points = pixels * 72 / DPI
            int lineSpacingPoints = (int)Math.Round(20.0 * 72.0 / 96.0);
            int maxWidth = 800; // pixels

            // Render text to a stream (PNG) with line spacing
            Stream renderedStream = RenderingUtils.DrawText(
                font,
                text,
                fontSize,
                (RenderingUtils.LineSpacingType)0, // default enum value
                lineSpacingPoints,
                maxWidth);

            // Save the rendered PNG
            using (var fileStream = File.Create(outputPath))
            {
                renderedStream.CopyTo(fileStream);
            }

            // Summary output
            Console.WriteLine($"Rendered paragraph using font \"{font.FontName}\" ({font.NumGlyphs} glyphs) to \"{outputPath}\".");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
