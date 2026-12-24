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
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/rendered.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var fontDef = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            string text = "Hello, Aspose Font!\nThis is a test paragraph.";
            double fontSize = 48;

            using Stream imageStream = RenderingUtils.DrawText(font, text, fontSize);
            using FileStream fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write);
            imageStream.CopyTo(fileStream);

            Console.WriteLine($"Rendered text using font '{font.FontName}' ({font.NumGlyphs} glyphs) to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
