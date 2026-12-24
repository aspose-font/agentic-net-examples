using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Ttf;

class Program
{
    static void Main()
    {
        const string inputPath = "samples/Montserrat-Regular.ttf";
        const string outputPath = "output/report.txt";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

            // Open the font
            Font font = Font.Open(FontType.TTF, inputPath);
            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Cast to TtfFont to access cmap table
            TtfFont ttfFont = font as TtfFont;
            if (ttfFont == null)
            {
                Console.Error.WriteLine($"Font is not a TrueType/OpenType font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Gather cmap mapping (all Unicode code points)
            var allCodes = new HashSet<uint>();
            var cmapTable = ttfFont.TtfTables.CMapTable;

            // Try to get a Unicode subtable directly
            var unicodeSubTable = cmapTable.FindUnicodeTable();
            if (unicodeSubTable != null)
            {
                var codes = unicodeSubTable.GetAllCodes();
                foreach (var code in codes)
                {
                    allCodes.Add(code);
                }
            }
            else
            {
                // Fallback: iterate all subtables via platform tables (platformId 3, specificId 1 or 10)
                var platformTables = cmapTable.GetPlatformTables(3, 1);
                foreach (var tbl in platformTables)
                {
                    var codes = tbl.GetAllCodes();
                    foreach (var code in codes)
                    {
                        allCodes.Add(code);
                    }
                }

                var platformTables10 = cmapTable.GetPlatformTables(3, 10);
                foreach (var tbl in platformTables10)
                {
                    var codes = tbl.GetAllCodes();
                    foreach (var code in codes)
                    {
                        allCodes.Add(code);
                    }
                }
            }

            // Detect Latin support
            string latinSample = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
            GlyphId[] latinGlyphs = font.GetGlyphsForText(latinSample);
            bool latinSupported = latinGlyphs != null && latinGlyphs.Length > 0;

            // Extract metrics
            var metrics = font.Metrics;
            uint unitsPerEm = metrics.UnitsPerEM;
            double typoAscender = metrics.TypoAscender;
            double typoDescender = metrics.TypoDescender;

            // Licensing mode (placeholder)
            string licensingMode = "Unknown";

            // Write report
            using (var writer = new StreamWriter(outputPath))
            {
                writer.WriteLine($"Font Name: {font.FontName}");
                writer.WriteLine($"Number of Glyphs: {font.NumGlyphs}");
                writer.WriteLine();
                writer.WriteLine("Latin Support:");
                writer.WriteLine(latinSupported ? "Yes" : "No");
                writer.WriteLine();
                writer.WriteLine("Metrics:");
                writer.WriteLine($"UnitsPerEM: {unitsPerEm}");
                writer.WriteLine($"TypoAscender: {typoAscender}");
                writer.WriteLine($"TypoDescender: {typoDescender}");
                writer.WriteLine();
                writer.WriteLine("Licensing Mode:");
                writer.WriteLine(licensingMode);
                writer.WriteLine();
                writer.WriteLine("Full CMap Mapping (Unicode code points):");
                foreach (var code in allCodes)
                {
                    writer.WriteLine($"U+{code:X4}");
                }
            }

            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) processed. Report saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
