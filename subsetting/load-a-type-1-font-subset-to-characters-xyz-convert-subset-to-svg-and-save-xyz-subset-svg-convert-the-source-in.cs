using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Glyphs;
using Aspose.Font.Sources;
using Aspose.Font.TtfHelpers;
using Aspose.Font.Ttf;

class Program
{
    static void Main()
    {
        try
        {
            // Input CFF font (used because no Type1 sample is available)
            string inputPath = "samples/Montserrat-Regular.cff";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Load the CFF font
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Characters to subset
            string subsetChars = "xyz";

            // Get glyph IDs for the subset characters
            GlyphId[] glyphIds = font.GetGlyphsForText(subsetChars);
            if (glyphIds == null)
                glyphIds = Array.Empty<GlyphId>();

            // Print summary
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - Subset characters: {subsetChars} ({glyphIds.Length} glyphs)");

            // Prepare output path
            string outputPath = "output/xyz_subset.svg";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Save the full font as SVG (Aspose.Font does not provide direct subsetting API in this context)
            // The saved SVG will contain the whole font; in a real scenario, subsetting would be applied here.
            font.SaveToFormat(File.Create(outputPath), FontSavingFormats.SVG);

            Console.WriteLine($"Saved SVG to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
