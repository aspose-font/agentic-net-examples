using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Renderers;
using Aspose.Font.Glyphs;
using SysBitmap = System.Drawing.Bitmap;
using SysGraphics = System.Drawing.Graphics;
using SysImageAttributes = System.Drawing.Imaging.ImageAttributes;
using SysColorMatrix = System.Drawing.Imaging.ColorMatrix;
using SysPixelFormat = System.Drawing.Imaging.PixelFormat;
using SysGraphicsUnit = System.Drawing.GraphicsUnit;
using SysRectangle = System.Drawing.Rectangle;
using SysRectangleF = System.Drawing.RectangleF;
using SysImageFormat = System.Drawing.Imaging.ImageFormat;

class Program
{
    static void Main()
    {
        try
        {
            // Input and output paths (hard‑coded)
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
            var fontDef = new FontDefinition(
                FontType.OTF,
                new FontFileDefinition("otf", new FileSystemStreamSource(inputPath))
            );
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Text to render
            string text = "Hello World!";
            double fontSize = 48.0;

            // Render text to a bitmap stream using Aspose.Font RenderingUtils
            using Stream textStream = RenderingUtils.DrawText(font, text, fontSize);
            using SysBitmap sourceBmp = new SysBitmap(textStream);

            // Prepare final bitmap with extra space for shadow
            int shadowOffset = 5;
            int finalWidth = sourceBmp.Width + shadowOffset;
            int finalHeight = sourceBmp.Height + shadowOffset;
            using SysBitmap finalBmp = new SysBitmap(finalWidth, finalHeight, SysPixelFormat.Format32bppArgb);
            using SysGraphics g = SysGraphics.FromImage(finalBmp);
            g.Clear(System.Drawing.Color.Transparent);

            // Draw shadow (gray tint) offset
            using SysImageAttributes shadowAttr = new SysImageAttributes();
            shadowAttr.SetColorMatrix(CreateTintMatrix(0.3f, 0.3f, 0.3f));
            SysRectangle shadowDest = new SysRectangle(shadowOffset, shadowOffset, sourceBmp.Width, sourceBmp.Height);
            g.DrawImage(
                sourceBmp,
                shadowDest,
                0,
                0,
                sourceBmp.Width,
                sourceBmp.Height,
                SysGraphicsUnit.Pixel,
                shadowAttr
            );

            // Draw main text (red tint) at original position
            using SysImageAttributes mainAttr = new SysImageAttributes();
            mainAttr.SetColorMatrix(CreateTintMatrix(1.0f, 0.0f, 0.0f));
            SysRectangle mainDest = new SysRectangle(0, 0, sourceBmp.Width, sourceBmp.Height);
            g.DrawImage(
                sourceBmp,
                mainDest,
                0,
                0,
                sourceBmp.Width,
                sourceBmp.Height,
                SysGraphicsUnit.Pixel,
                mainAttr
            );

            // Save final image as PNG
            finalBmp.Save(outputPath, SysImageFormat.Png);

            // Summary output
            Console.WriteLine($"Rendered \"{text}\" to {outputPath} using font {font.FontName} ({font.NumGlyphs} glyphs).");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }

    // Helper to create a simple tint color matrix
    private static SysColorMatrix CreateTintMatrix(float r, float g, float b)
    {
        return new SysColorMatrix(new float[][]
        {
            new float[] { r, 0, 0, 0, 0 },
            new float[] { 0, g, 0, 0, 0 },
            new float[] { 0, 0, b, 0, 0 },
            new float[] { 0, 0, 0, 1, 0 },
            new float[] { 0, 0, 0, 0, 1 }
        });
    }
}
