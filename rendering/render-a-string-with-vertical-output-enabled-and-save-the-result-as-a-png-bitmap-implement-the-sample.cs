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
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            string outputPath = "output/vertical_text.png";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var fd = new FontDefinition(FontType.OTF, new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fd);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            string text = "Hello";
            double fontSize = 48;
            Stream bitmapStream = RenderingUtils.DrawText(font, text, fontSize);
            using var bitmap = new System.Drawing.Bitmap(bitmapStream);
            bitmap.RotateFlip(System.Drawing.RotateFlipType.Rotate90FlipNone);
            bitmap.Save(outputPath, System.Drawing.Imaging.ImageFormat.Png);

            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) rendered to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
