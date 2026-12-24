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
            // Paths
            string woffInput = "samples/Montserrat-Regular.woff";
            string otfInput = "samples/SourceCodePro-Regular.otf";
            string outputFolder = "output";
            string woffGlyphListPath = Path.Combine(outputFolder, "woff_glyph_list.txt");
            string otfReportPath = Path.Combine(outputFolder, "otf_glyph_report.txt");

            // Verify input files exist
            if (!File.Exists(woffInput))
            {
                Console.Error.WriteLine($"File not found: {woffInput}");
                Environment.ExitCode = 1;
                return;
            }
            if (!File.Exists(otfInput))
            {
                Console.Error.WriteLine($"File not found: {otfInput}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directories exist
            Directory.CreateDirectory(Path.GetDirectoryName(woffGlyphListPath));
            Directory.CreateDirectory(Path.GetDirectoryName(otfReportPath));

            // ---------- Load WOFF, convert to TTF, list glyph IDs ----------
            var woffDef = new FontDefinition(
                FontType.TTF,
                new FontFileDefinition("woff", new FileSystemStreamSource(woffInput))
            );
            Font woffFont = Font.Open(woffDef);
            if (woffFont == null)
            {
                Console.Error.WriteLine("Failed to open WOFF font.");
                Environment.ExitCode = 1;
                return;
            }

            Font ttfFont = woffFont.Convert(FontType.TTF);
            if (ttfFont == null)
            {
                Console.Error.WriteLine("Failed to convert WOFF to TTF.");
                Environment.ExitCode = 1;
                return;
            }

            GlyphId[] woffGlyphIds = ttfFont.GetAllGlyphIds() ?? Array.Empty<GlyphId>();
            string[] woffLines = new string[woffGlyphIds.Length];
            for (int i = 0; i < woffGlyphIds.Length; i++)
            {
                woffLines[i] = woffGlyphIds[i].ToString();
            }
            File.WriteAllLines(woffGlyphListPath, woffLines);

            Console.WriteLine($"{ttfFont.FontName} ({ttfFont.NumGlyphs} glyphs) converted from WOFF and saved glyph list to {woffGlyphListPath}");

            // ---------- Load OTF, process text, handle missing glyphs ----------
            var otfDef = new FontDefinition(
                FontType.OTF,
                new FontFileDefinition("otf", new FileSystemStreamSource(otfInput))
            );
            Font otfFont = Font.Open(otfDef);
            if (otfFont == null)
            {
                Console.Error.WriteLine("Failed to open OTF font.");
                Environment.ExitCode = 1;
                return;
            }

            string sampleText = "Hello, 世界!";
            GlyphId[] textGlyphIds = otfFont.GetGlyphsForText(sampleText) ?? Array.Empty<GlyphId>();
            var reportLines = new System.Collections.Generic.List<string>();
            for (int i = 0; i < sampleText.Length && i < textGlyphIds.Length; i++)
            {
                char ch = sampleText[i];
                GlyphId gid = textGlyphIds[i];
                var glyph = otfFont.GetGlyphById(gid);
                string status = glyph == null ? "missing" : "found";
                reportLines.Add($"{ch} (U+{((int)ch):X4}) -> GlyphId {gid} ({status})");
            }
            File.WriteAllLines(otfReportPath, reportLines);

            Console.WriteLine($"{otfFont.FontName} ({otfFont.NumGlyphs} glyphs) processed text and saved report to {otfReportPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
