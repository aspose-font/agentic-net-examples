using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;
using Aspose.Font.Renderers;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "samples/Montserrat-Regular.ttf";
            string outputPath = "output/metrics.txt";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var fontDef = new FontDefinition(FontType.TTF, "ttf", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            TtfFont ttfFont = font as TtfFont;
            if (ttfFont == null)
            {
                Console.Error.WriteLine("The selected font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            var cmapTable = ttfFont.TtfTables.CMapTable;
            if (cmapTable == null)
            {
                Console.Error.WriteLine("CMap table not found.");
                Environment.ExitCode = 1;
                return;
            }

            var subTable = cmapTable.FindUnicodeTable();
            if (subTable == null)
            {
                // Fallback: try Microsoft Unicode platform tables (platformId=3, platformSpecificId=1 or 10)
                var platformTables = cmapTable.GetPlatformTables(3, 1);
                if (platformTables == null || platformTables.Length == 0)
                {
                    platformTables = cmapTable.GetPlatformTables(3, 10);
                }
                if (platformTables != null && platformTables.Length > 0)
                {
                    subTable = platformTables[0];
                }
            }

            if (subTable == null)
            {
                Console.Error.WriteLine("Suitable cmap subtable not found.");
                Environment.ExitCode = 1;
                return;
            }

            IList<uint> codes = subTable.GetAllCodes();
            if (codes == null)
            {
                Console.Error.WriteLine("Failed to retrieve code points.");
                Environment.ExitCode = 1;
                return;
            }

            int totalCount = codes.Count;
            int nonLatinCount = 0;
            foreach (uint code in codes)
            {
                if (!IsLatin(code))
                {
                    nonLatinCount++;
                }
            }

            string content = $"Total Unicode code points: {totalCount}{Environment.NewLine}" +
                             $"Non-Latin Unicode code points: {nonLatinCount}{Environment.NewLine}";
            File.WriteAllText(outputPath, content);

            Console.WriteLine($"{font.FontName}: {nonLatinCount} non-Latin code points (out of {totalCount}) saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }

    static bool IsLatin(uint code)
    {
        // Basic Latin
        if (code <= 0x007F) return true;
        // Latin-1 Supplement
        if (code >= 0x0080 && code <= 0x00FF) return true;
        // Latin Extended-A
        if (code >= 0x0100 && code <= 0x017F) return true;
        // Latin Extended-B
        if (code >= 0x0180 && code <= 0x024F) return true;
        // Latin Extended Additional
        if (code >= 0x1E00 && code <= 0x1EFF) return true;
        // IPA Extensions (optional, not Latin)
        return false;
    }
}
