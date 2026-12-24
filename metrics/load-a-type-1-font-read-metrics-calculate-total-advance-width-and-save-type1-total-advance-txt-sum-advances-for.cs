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
            // Input font (CFF) – used as a Type1-like example
            string inputPath = "samples/Montserrat-Regular.cff";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Load the font
            var fontDef = new FontDefinition(
                FontType.CFF,
                new FontFileDefinition("cff", new FileSystemStreamSource(inputPath))
            );
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Sample text to measure
            string sampleText = "Hello World";

            // Get glyph IDs for the text (may contain null for missing glyphs)
            GlyphId[] glyphIds = font.GetGlyphsForText(sampleText);
            double totalAdvance = 0.0;

            foreach (GlyphId gid in glyphIds)
            {
                if (gid == null)
                    continue;

                Glyph glyph = font.GetGlyphById(gid);
                if (glyph == null)
                    continue;

                // Use horizontal metric WidthVectorX as advance width
                totalAdvance += glyph.WidthVectorX;
            }

            // Output file
            string outputPath = "output/type1_total_advance.txt";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
            File.WriteAllText(outputPath, totalAdvance.ToString());

            // Summary
            Console.WriteLine($"Font: {font.FontName} ({font.NumGlyphs} glyphs)");
            Console.WriteLine($"Sample text: \"{sampleText}\"");
            Console.WriteLine($"Total unkerned advance width: {totalAdvance}");
            Console.WriteLine($"Result saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
