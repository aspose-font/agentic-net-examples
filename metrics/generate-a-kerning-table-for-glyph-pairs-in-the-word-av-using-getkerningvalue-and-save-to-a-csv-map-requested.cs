using System;
using System.IO;
using System.Collections.Generic;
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
            string outputPath = "output/kerning_AV.csv";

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
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Map characters to glyph IDs
            GlyphId gidA = font.Encoding.UnicodeToGid('A');
            GlyphId gidV = font.Encoding.UnicodeToGid('V');

            if (gidA == null || gidV == null)
            {
                Console.Error.WriteLine("One or more required glyphs not found in the font.");
                Environment.ExitCode = 1;
                return;
            }

            // Get kerning value for the pair "AV"
            double kerning = font.Metrics.GetKerningValue(gidA, gidV);

            // Prepare CSV content
            var lines = new List<string>
            {
                "FirstChar,SecondChar,Kerning",
                $"A,V,{kerning}"
            };

            // Write CSV file
            File.WriteAllLines(outputPath, lines);

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - Kerning CSV saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
