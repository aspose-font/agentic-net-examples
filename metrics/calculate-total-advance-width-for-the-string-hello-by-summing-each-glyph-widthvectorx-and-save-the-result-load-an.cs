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
            string outputPath = "output/hello_width.txt";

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
            var fontDef = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Text to measure
            string text = "Hello";
            double totalWidth = 0.0;

            foreach (char ch in text)
            {
                GlyphId gid = font.Encoding.DecodeToGid(ch);
                if (gid == null)
                    continue; // missing glyph, skip

                Glyph glyph = font.GetGlyphById(gid);
                if (glyph == null)
                    continue; // safety check

                totalWidth += glyph.WidthVectorX;
            }

            // Save the result
            File.WriteAllText(outputPath, totalWidth.ToString("F4"));

            // Summary output
            Console.WriteLine($"Font: {font.FontName}, Glyphs: {font.NumGlyphs}, Total width for \"{text}\": {totalWidth:F4}, saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
