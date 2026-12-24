using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;
using Aspose.Font.Ttf;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/vertical_sum.txt";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the font using the correct CFF loading pattern
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Multi-line text to process
            string text = "Hello\nWorld\nAspose";

            // Get glyph IDs for the text
            GlyphId[] glyphIds = font.GetGlyphsForText(text);
            double totalVerticalAdvance = 0.0;

            foreach (GlyphId gid in glyphIds)
            {
                if (gid == null)
                    continue; // missing glyph ID

                Glyph glyph = font.GetGlyphById(gid);
                if (glyph == null)
                    continue; // missing glyph

                // Sum the vertical advance (WidthVectorY)
                totalVerticalAdvance += glyph.WidthVectorY;
            }

            // Write the result to the output file
            File.WriteAllText(outputPath, totalVerticalAdvance.ToString());

            // Print summary
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - Vertical advance sum: {totalVerticalAdvance} saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
