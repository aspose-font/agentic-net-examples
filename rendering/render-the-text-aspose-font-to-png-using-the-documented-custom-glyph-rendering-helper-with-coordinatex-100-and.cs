using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Renderers;

try
{
    // Default input and output paths
    string inputPath = "samples/Montserrat-Regular.cff";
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

    // Load the font
    var fd = new FontDefinition(FontType.CFF, new FontFileDefinition("cff", new FileSystemStreamSource(inputPath)));
    Aspose.Font.Font font = Aspose.Font.Font.Open(fd);

    // Render text to a PNG stream using RenderingUtils
    using Stream textStream = RenderingUtils.DrawText(font, "Aspose Font", 48);
    using Image renderedImage = Image.FromStream(textStream);

    // Create a larger bitmap to apply offset (100,150)
    int offsetX = 100;
    int offsetY = 150;
    int finalWidth = renderedImage.Width + offsetX;
    int finalHeight = renderedImage.Height + offsetY;

    using Bitmap finalBitmap = new Bitmap(finalWidth, finalHeight);
    using (Graphics g = Graphics.FromImage(finalBitmap))
    {
        g.Clear(Color.Transparent);
        g.DrawImage(renderedImage, offsetX, offsetY, renderedImage.Width, renderedImage.Height);
    }

    // Save the final PNG
    finalBitmap.Save(outputPath, ImageFormat.Png);

    // Summary output
    Console.WriteLine($"Font: {font.FontName} ({font.NumGlyphs} glyphs)");
    Console.WriteLine($"Rendered text saved to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
