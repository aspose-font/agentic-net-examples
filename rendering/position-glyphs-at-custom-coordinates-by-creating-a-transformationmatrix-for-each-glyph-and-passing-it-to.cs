using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Renderers;

namespace CustomDrawText
{
    public class Program
    {
        public static void Main()
        {
            try
            {
                // Hard‑coded input and output paths
                string inputPath = "samples/SourceCodePro-Regular.otf";
                string outputPath = "output/rendered.png";

                // Input file existence check
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    Environment.ExitCode = 1;
                    return;
                }

                // Ensure output directory exists
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                // Load the font
                var fontDef = new FontDefinition(
                    FontType.OTF,
                    new FontFileDefinition("otf", new FileSystemStreamSource(inputPath))
                );
                Font font = Font.Open(fontDef);

                Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) loaded.");

                // Text to render
                string text = "Hello, Aspose!";
                double fontSize = 72.0; // points

                // Render text to a bitmap stream
                using Stream imageStream = RenderingUtils.DrawText(font, text, fontSize);

                // Save the bitmap as PNG
                using (var fileStream = File.Create(outputPath))
                {
                    imageStream.CopyTo(fileStream);
                }

                Console.WriteLine($"Rendered text saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
                Environment.ExitCode = 1;
            }
        }
    }
}
