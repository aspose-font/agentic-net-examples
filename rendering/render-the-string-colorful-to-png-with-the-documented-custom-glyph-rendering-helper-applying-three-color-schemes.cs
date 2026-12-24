using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Rendering;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;
using Aspose.Font.Renderers;

class Program
{
    static void Main()
    {
        try
        {
            // Input font (CFF or OTF that works with rendering)
            string inputPath = "samples/SourceCodePro-Regular.otf";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Output image
            string outputPath = "output/Colorful.png";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

            // Load font
            var fontDef = new FontDefinition(FontType.OTF, new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);

            // Render the text "Colorful" to a PNG stream
            using (Stream pngStream = RenderingUtils.DrawText(font, "Colorful", 72))
            using (FileStream outFile = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                pngStream.CopyTo(outFile);
            }

            // Summary
            Console.WriteLine($"Rendered \"Colorful\" using {font.FontName} ({font.NumGlyphs} glyphs) to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
