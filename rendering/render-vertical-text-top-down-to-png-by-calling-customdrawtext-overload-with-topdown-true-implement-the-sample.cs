using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Renderers;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;

class Program
{
    static void Main()
    {
        string inputPath = "samples/SourceCodePro-Regular.otf";
        string outputPath = "output/vertical.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            var fontDef = new FontDefinition(FontType.OTF, new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs)");

            string text = "Top Down";
            bool topDown = true;
            using Stream imageStream = CustomDrawText(font, text, 48, topDown);
            using FileStream fileStream = File.Create(outputPath);
            imageStream.CopyTo(fileStream);

            Console.WriteLine($"Saved vertical text image to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }

    static Stream CustomDrawText(Font font, string text, double fontSize, bool topDown)
    {
        string processedText = topDown ? string.Join("\n", text.ToCharArray()) : text;
        return RenderingUtils.DrawText(font, processedText, fontSize);
    }
}
