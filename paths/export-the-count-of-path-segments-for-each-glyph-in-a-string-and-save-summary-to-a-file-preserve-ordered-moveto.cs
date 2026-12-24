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
            // Hard‑coded input and output paths
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/glyph_segments.txt";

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
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Text to analyse
            string text = "Hello, World!";

            var lines = new List<string>();
            lines.Add($"Font: {font.FontName} ({font.NumGlyphs} glyphs)");
            lines.Add($"Text: \"{text}\"");
            lines.Add("Char\tGlyphId\tSegments");

            foreach (char ch in text)
            {
                // Get glyph identifier for the character
                GlyphId gid = font.Encoding.DecodeToGid(ch);
                if (gid == null)
                {
                    lines.Add($"{ch}\tN/A\t0");
                    continue;
                }

                // Retrieve the glyph object
                Glyph glyph = font.GetGlyphById(gid);
                int segmentCount = 0;

                if (glyph != null && !glyph.IsEmpty && glyph.Path != null && glyph.Path.Segments != null)
                {
                    segmentCount = glyph.Path.Segments.Count;
                }

                // Convert GlyphId to numeric value for reporting
                uint gidValue = gid.ToGlyphUInt32Id().Value;
                lines.Add($"{ch}\t{gidValue}\t{segmentCount}");
            }

            // Write summary to file
            File.WriteAllLines(outputPath, lines);

            // Print short console summary
            Console.WriteLine($"Processed {text.Length} characters from \"{font.FontName}\". Output written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
