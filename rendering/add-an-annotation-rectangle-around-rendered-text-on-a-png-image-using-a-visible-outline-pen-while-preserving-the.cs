using System;
using System.IO;
using Aspose.Font;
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

            string outputPath = "output/rendered.png";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            Font font = Font.Open(FontType.OTF, inputPath);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            string text = "Hello, Aspose!";
            double fontSize = 48.0;

            using (Stream stream = RenderingUtils.DrawText(font, text, fontSize))
            {
                using (var bitmap = new System.Drawing.Bitmap(stream))
                {
                    using (var graphics = System.Drawing.Graphics.FromImage(bitmap))
                    {
                        using (var pen = new System.Drawing.Pen(System.Drawing.Color.Red, 2))
                        {
                            graphics.DrawRectangle(pen, 0, 0, bitmap.Width - 1, bitmap.Height - 1);
                        }
                    }

                    bitmap.Save(outputPath, System.Drawing.Imaging.ImageFormat.Png);
                }
            }

            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) rendered to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
