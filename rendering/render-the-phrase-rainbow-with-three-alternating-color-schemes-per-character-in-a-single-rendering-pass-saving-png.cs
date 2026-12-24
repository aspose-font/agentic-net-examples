using Aspose.Font;
using Aspose.Font.Sources;
using System;
using System.IO;
using System.Drawing.Imaging;
using System.Drawing.Text;

using SysFont = System.Drawing.Font;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/rainbow.png";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Open font with Aspose.Font
            Font font = Font.Open(FontType.OTF, inputPath);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Load the same font into GDI+ for drawing
            PrivateFontCollection pfc = new PrivateFontCollection();
            pfc.AddFontFile(inputPath);
            if (pfc.Families.Length == 0)
            {
                Console.Error.WriteLine("Failed to load font into GDI+.");
                Environment.ExitCode = 1;
                return;
            }
            SysFont sysFont = new SysFont(pfc.Families[0], 48f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);

            string text = "Rainbow";
            System.Drawing.Color[] colors = new System.Drawing.Color[]
            {
                System.Drawing.Color.Red,
                System.Drawing.Color.Green,
                System.Drawing.Color.Blue
            };

            // Measure total size
            using (var tempBmp = new System.Drawing.Bitmap(1, 1))
            using (var tempG = System.Drawing.Graphics.FromImage(tempBmp))
            {
                tempG.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
                System.Drawing.SizeF totalSize = tempG.MeasureString(text, sysFont);
                int bmpWidth = (int)Math.Ceiling(totalSize.Width) + 10;
                int bmpHeight = (int)Math.Ceiling(totalSize.Height) + 10;

                using (var bitmap = new System.Drawing.Bitmap(bmpWidth, bmpHeight))
                using (var graphics = System.Drawing.Graphics.FromImage(bitmap))
                {
                    graphics.Clear(System.Drawing.Color.White);
                    graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

                    float x = 5f;
                    float y = 5f;

                    for (int i = 0; i < text.Length; i++)
                    {
                        string ch = text[i].ToString();
                        System.Drawing.Brush brush = new System.Drawing.SolidBrush(colors[i % colors.Length]);
                        System.Drawing.SizeF charSize = graphics.MeasureString(ch, sysFont);
                        graphics.DrawString(ch, sysFont, brush, x, y);
                        x += charSize.Width;
                    }

                    // Save PNG
                    bitmap.Save(outputPath, ImageFormat.Png);
                }
            }

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) -> {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
