using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Type1;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded input and output paths
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/font-info.txt";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

            // Load the font (CFF format)
            var fontDef = new FontDefinition(
                FontType.CFF,
                "cff",
                new FileSystemStreamSource(inputPath));

            Font baseFont = Font.Open(fontDef);

            // Try to treat it as a Type1Font if possible; otherwise use the base Font
            Type1Font? type1Font = baseFont as Type1Font;

            // Extract information using the most derived type available
            string fontName = (type1Font?.FontName) ?? baseFont.FontName ?? "(none)";
            string fontFamily = (type1Font?.FontFamily) ?? baseFont.FontFamily ?? "(none)";
            string style = (type1Font?.Style) ?? baseFont.Style ?? "(none)";
            int glyphCount = (type1Font?.NumGlyphs) ?? baseFont.NumGlyphs;

            // Write information to the output text file
            using (var writer = new StreamWriter(outputPath))
            {
                writer.WriteLine($"Font Name   : {fontName}");
                writer.WriteLine($"Font Family : {fontFamily}");
                writer.WriteLine($"Style       : {style}");
                writer.WriteLine($"Glyph Count : {glyphCount}");
            }

            // Summary output
            Console.WriteLine($"Extracted info from \"{fontName}\" ({glyphCount} glyphs) to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
