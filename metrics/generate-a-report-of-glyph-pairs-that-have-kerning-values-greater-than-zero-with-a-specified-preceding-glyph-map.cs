using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;
using Aspose.Font.Ttf;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/kerning_report.txt";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Open the font
            Font font = Font.Open(FontType.OTF, inputPath);
            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Define preceding glyph (character) and characters to test
            char precedingChar = 'A';
            string testCharacters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

            // Get GlyphId for preceding character
            GlyphId precedingGid = font.Encoding.UnicodeToGid(precedingChar);
            if (precedingGid == null)
            {
                Console.Error.WriteLine($"Preceding character '{precedingChar}' not present in font.");
                Environment.ExitCode = 1;
                return;
            }

            var positiveKerningPairs = new List<string>();

            foreach (char c in testCharacters)
            {
                GlyphId gid = font.Encoding.UnicodeToGid(c);
                if (gid == null)
                {
                    // Missing glyph, skip
                    continue;
                }

                double kerning = font.Metrics.GetKerningValue(precedingGid, gid);

                // Retain zero or negative values internally, but report only positive ones
                if (kerning > 0)
                {
                    string line = $"{precedingChar} + {c} : Kerning = {kerning}";
                    positiveKerningPairs.Add(line);
                }
            }

            // Write report
            using (var writer = new StreamWriter(outputPath))
            {
                writer.WriteLine($"Kerning report for preceding glyph '{precedingChar}'");
                writer.WriteLine($"Font: {font.FontName} ({font.NumGlyphs} glyphs)");
                writer.WriteLine();

                if (positiveKerningPairs.Count == 0)
                {
                    writer.WriteLine("No positive kerning pairs found.");
                }
                else
                {
                    foreach (var line in positiveKerningPairs)
                    {
                        writer.WriteLine(line);
                    }
                }
            }

            // Summary
            Console.WriteLine($"Processed {testCharacters.Length} characters.");
            Console.WriteLine($"Found {positiveKerningPairs.Count} kerning pairs with positive value.");
            Console.WriteLine($"Report written to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
