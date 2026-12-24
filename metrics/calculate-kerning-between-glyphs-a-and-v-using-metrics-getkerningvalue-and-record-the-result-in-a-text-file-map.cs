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
            string outputPath = "output/kerning.txt";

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
            var fontDef = new FontDefinition(FontType.OTF,
                new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Map characters to glyph IDs
            GlyphId aGid = font.Encoding.UnicodeToGid('A');
            GlyphId vGid = font.Encoding.UnicodeToGid('V');

            if (aGid == null || vGid == null)
            {
                Console.Error.WriteLine("One or both glyphs (A, V) not found in the font.");
                Environment.ExitCode = 1;
                return;
            }

            // Calculate kerning value
            double kerning = font.Metrics.GetKerningValue(aGid, vGid);

            // Write result to file
            File.WriteAllText(outputPath, kerning.ToString());

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs)");
            Console.WriteLine($"Kerning between 'A' and 'V': {kerning}");
            Console.WriteLine($"Result written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
