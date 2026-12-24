using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        const string inputPath = "samples/SourceCodePro-Regular.otf";
        const string outputPath = "output/kerning.txt";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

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

            // Obtain glyph IDs for 'A' and 'V'
            GlyphId gidA = font.Encoding.UnicodeToGid('A');
            GlyphId gidV = font.Encoding.UnicodeToGid('V');

            if (gidA == null || gidV == null)
            {
                Console.Error.WriteLine("One or both glyphs ('A' or 'V') not found in the font.");
                Environment.ExitCode = 1;
                return;
            }

            // Calculate kerning value
            double kerning = font.Metrics.GetKerningValue(gidA, gidV);

            // Write result to file
            string result = $"Kerning between 'A' and 'V': {kerning}";
            File.WriteAllText(outputPath, result);

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs)");
            Console.WriteLine(result);
            Console.WriteLine($"Result written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
