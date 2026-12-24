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
            string outputPath = "output/digit_glyph_ids.txt";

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

            if (font.Encoding == null)
            {
                Console.Error.WriteLine("Font encoding is unavailable.");
                Environment.ExitCode = 1;
                return;
            }

            // Decode glyph IDs for digits 0-9
            var lines = new List<string>();
            for (char ch = '0'; ch <= '9'; ch++)
            {
                GlyphId gid = font.Encoding.DecodeToGid((uint)ch);
                string gidStr = gid?.ToString() ?? "null";
                lines.Add($"{ch}: {gidStr}");
            }

            // Write results to the output file
            File.WriteAllLines(outputPath, lines);

            // Summary output
            Console.WriteLine($"Font '{font.FontName}' ({font.NumGlyphs} glyphs) processed. Glyph IDs for digits written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
