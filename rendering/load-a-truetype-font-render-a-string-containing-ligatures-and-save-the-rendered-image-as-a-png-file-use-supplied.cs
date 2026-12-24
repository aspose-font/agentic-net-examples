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
            string inputPath = "samples/Montserrat-Regular.woff";
            string outputPath = "output/rendered.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            var fontDef = new FontDefinition(
                FontType.TTF,
                new FontFileDefinition("woff", new FileSystemStreamSource(inputPath))
            );

            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            string text = "\uFB01\uFB02\uFB03"; // ﬁ ﬂ ﬃ ligatures
            double fontSize = 48;

            using Stream imageStream = RenderingUtils.DrawText(font, text, fontSize);
            if (imageStream == null)
            {
                Console.Error.WriteLine("Failed to render text.");
                Environment.ExitCode = 1;
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (FileStream fileStream = File.Create(outputPath))
            {
                imageStream.CopyTo(fileStream);
            }

            Console.WriteLine($"Rendered ligatures to {outputPath} using font {font.FontName} ({font.NumGlyphs} glyphs).");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
