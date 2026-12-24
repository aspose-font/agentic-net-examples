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
        // Hardcoded paths
        string inputPath = "samples/Montserrat-Regular.cff";
        string outputPath = "output/kerning.csv";

        // Input file existence check
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

        try
        {
            // Load the font (CFF)
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Text to process
            string text = "AV";

            // Obtain glyph IDs for each character, handling missing glyphs
            List<GlyphId> glyphIds = new List<GlyphId>();
            foreach (char ch in text)
            {
                GlyphId gid = font.Encoding.UnicodeToGid(ch);
                if (gid == null)
                {
                    Console.Error.WriteLine($"Missing glyph for character: {ch}");
                    Environment.ExitCode = 1;
                    return;
                }
                glyphIds.Add(gid);
            }

            // Compute kerning for adjacent pairs
            List<string> csvLines = new List<string>();
            csvLines.Add("First,Second,Kerning");
            for (int i = 0; i < glyphIds.Count - 1; i++)
            {
                GlyphId left = glyphIds[i];
                GlyphId right = glyphIds[i + 1];
                double kerning = font.Metrics.GetKerningValue(left, right);
                char leftChar = text[i];
                char rightChar = text[i + 1];
                csvLines.Add($"{leftChar},{rightChar},{kerning}");
            }

            // Write CSV
            File.WriteAllLines(outputPath, csvLines);

            // Summary
            Console.WriteLine($"Font: {font.FontName} ({font.NumGlyphs} glyphs)");
            Console.WriteLine($"Processed text \"{text}\", generated {glyphIds.Count} glyph IDs.");
            Console.WriteLine($"Kerning data saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
