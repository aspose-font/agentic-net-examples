using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        try
        {
            // Input font files (hard‑coded)
            string[] inputPaths = new[]
            {
                "samples/Montserrat-Bold.ttf",
                "samples/Montserrat-Regular.cff",
                "samples/Montserrat-Regular.otf",
                "samples/Montserrat-Regular.ttf",
                "samples/Montserrat-Regular.woff",
                "samples/Montserrat-Regular.woff2",
                "samples/SourceCodePro-Regular.otf"
            };

            // Output report
            string outputPath = "output/latin_report.txt";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var reportLines = new List<string>();
            reportLines.Add($"Latin symbols detection report – {DateTime.Now}");
            reportLines.Add(new string('=', 50));

            // Latin characters to test
            const string latinChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";

            foreach (var inputPath in inputPaths)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    Environment.ExitCode = 1;
                    return;
                }

                // Determine FontType from extension
                FontType fontType = GetFontTypeFromExtension(Path.GetExtension(inputPath));

                // Determine file extension string for FontFileDefinition (without dot)
                string fileExtension = Path.GetExtension(inputPath).TrimStart('.').ToLowerInvariant();

                // Build FontDefinition
                var fd = new FontDefinition(
                    fontType,
                    new FontFileDefinition(fileExtension, new FileSystemStreamSource(inputPath))
                );

                // Open the font
                Font font = Font.Open(fd);
                if (font == null)
                {
                    Console.Error.WriteLine($"Failed to open font: {inputPath}");
                    Environment.ExitCode = 1;
                    return;
                }

                // Gather basic info
                string fontName = font.FontName ?? "(unnamed)";
                int totalGlyphs = font.NumGlyphs;

                // Detect Latin glyphs
                GlyphId[] glyphIds = font.GetGlyphsForText(latinChars);
                int foundGlyphs = glyphIds?.Count(g => g != null) ?? 0;
                int missingGlyphs = latinChars.Length - foundGlyphs;

                // Add to report
                reportLines.Add($"Font: {fontName}");
                reportLines.Add($"  Path: {inputPath}");
                reportLines.Add($"  Total glyphs: {totalGlyphs}");
                reportLines.Add($"  Latin characters: {latinChars.Length}");
                reportLines.Add($"  Latin glyphs found: {foundGlyphs}");
                reportLines.Add($"  Missing glyphs: {missingGlyphs}");
                reportLines.Add(string.Empty);
            }

            // Write report
            File.WriteAllLines(outputPath, reportLines);

            // Summary output
            Console.WriteLine($"Report written to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }

    // Helper: map file extension to FontType
    private static FontType GetFontTypeFromExtension(string ext)
    {
        return ext.ToLowerInvariant() switch
        {
            ".ttf" => FontType.TTF,
            ".otf" => FontType.OTF,
            ".cff" => FontType.CFF,
            ".woff" => FontType.TTF,   // WOFF opened as TTF per documentation
            ".woff2" => FontType.TTF,  // WOFF2 opened as TTF per documentation
            _ => throw new NotSupportedException($"Unsupported font extension: {ext}")
        };
    }
}
