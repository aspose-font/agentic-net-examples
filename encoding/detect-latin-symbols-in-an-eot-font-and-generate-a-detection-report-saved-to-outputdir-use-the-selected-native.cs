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
            string outputPath = "output/detection_report.txt";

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

            // Collect detection data
            GlyphId[] allGlyphIds = font.GetAllGlyphIds();
            List<string> reportLines = new List<string>();
            int latinCount = 0;

            foreach (GlyphId gid in allGlyphIds)
            {
                uint unicode = font.Encoding.GidToUnicode(gid);
                string line;
                if (unicode == 0)
                {
                    line = $"{gid} -> Notdef (missing glyph)";
                }
                else
                {
                    bool isLatin = unicode <= 0x00FF;
                    if (isLatin) latinCount++;
                    string unicodeHex = $"U+{unicode:X4}";
                    line = $"{gid} -> {unicodeHex}{(isLatin ? " (Latin)" : "")}";
                }
                reportLines.Add(line);
            }

            // Write report
            File.WriteAllLines(outputPath, reportLines);

            // Summary
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) processed.");
            Console.WriteLine($"Latin symbols detected: {latinCount}");
            Console.WriteLine($"Report saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
