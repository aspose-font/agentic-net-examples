using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/metrics.txt";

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
            var fontDef = new FontDefinition(FontType.OTF,
                new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Retrieve metrics
            var metrics = font.Metrics;
            double ascender = metrics.TypoAscender;
            double descender = metrics.TypoDescender;
            double typographicHeight = ascender - descender;

            // Example glyph handling (missing glyphs)
            string sampleText = "Hello, World!";
            GlyphId[] glyphIds = font.GetGlyphsForText(sampleText);
            // No further action needed; just demonstrating that we can request glyphs.

            // Write metrics to output file
            string content = $"FontName: {font.FontName}{Environment.NewLine}" +
                             $"TypoAscender: {ascender}{Environment.NewLine}" +
                             $"TypoDescender: {descender}{Environment.NewLine}" +
                             $"TypographicHeight: {typographicHeight}{Environment.NewLine}";
            File.WriteAllText(outputPath, content);

            // Summary output
            Console.WriteLine($"{font.FontName}: Typographic height = {typographicHeight} (Ascender={ascender}, Descender={descender}) saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
