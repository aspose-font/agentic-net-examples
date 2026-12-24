using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Ttf;
using Aspose.Font.TtfHelpers;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        // Hard‑coded input and output paths
        string ttfInputPath = "samples/Montserrat-Regular.ttf";
        string otfInputPath = "samples/SourceCodePro-Regular.otf";
        string ttfOutputPath = "output/ttfCopy.ttf";
        string summaryOutputPath = "output/glyphInfo.txt";

        // Verify input files exist
        if (!File.Exists(ttfInputPath))
        {
            Console.Error.WriteLine($"File not found: {ttfInputPath}");
            Environment.ExitCode = 1;
            return;
        }
        if (!File.Exists(otfInputPath))
        {
            Console.Error.WriteLine($"File not found: {otfInputPath}");
            Environment.ExitCode = 1;
            return;
        }

        // Ensure output directories exist
        Directory.CreateDirectory(Path.GetDirectoryName(ttfOutputPath));
        Directory.CreateDirectory(Path.GetDirectoryName(summaryOutputPath));

        try
        {
            // ---------- Load TrueType font ----------
            var ttfFileDef = new FontFileDefinition("ttf", new FileSystemStreamSource(ttfInputPath));
            var ttfDef = new FontDefinition(FontType.TTF, ttfFileDef);
            Font baseTtfFont = Font.Open(ttfDef);
            if (baseTtfFont == null)
            {
                Console.Error.WriteLine("Failed to open TTF font.");
                Environment.ExitCode = 1;
                return;
            }

            var ttfFont = baseTtfFont as TtfFont;
            if (ttfFont == null)
            {
                Console.Error.WriteLine("Loaded font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            // Retrieve glyph with numeric ID 65 (character 'A')
            Glyph glyphA = ttfFont.GetGlyphById(65);
            bool glyphAExists = glyphA != null;

            // Obtain width via metrics (if glyph exists)
            double glyphAWidth = 0;
            if (glyphAExists)
            {
                // Find the corresponding GlyphId instance
                GlyphId gid65 = null;
                GlyphId[] allIds = ttfFont.GetAllGlyphIds();
                if (allIds != null)
                {
                    foreach (var gid in allIds)
                    {
                        if (gid != null && gid.ToGlyphUInt32Id().Value == 65)
                        {
                            gid65 = gid;
                            break;
                        }
                    }
                }
                if (gid65 != null)
                {
                    glyphAWidth = ttfFont.Metrics.GetGlyphWidth(gid65);
                }
            }

            // Save a copy of the TrueType font
            ttfFont.Save(ttfOutputPath);

            // ---------- Load OpenType font ----------
            var otfFileDef = new FontFileDefinition("otf", new FileSystemStreamSource(otfInputPath));
            var otfDef = new FontDefinition(FontType.OTF, otfFileDef);
            Font otfFont = Font.Open(otfDef);
            if (otfFont == null)
            {
                Console.Error.WriteLine("Failed to open OTF font.");
                Environment.ExitCode = 1;
                return;
            }

            // Try to get glyphs for a character that may be missing
            string testChar = "Ω";
            GlyphId[] otfGlyphIds = otfFont.GetGlyphsForText(testChar);
            bool otfHasGlyph = otfGlyphIds != null && otfGlyphIds.Length > 0;

            // ---------- Write summary to console ----------
            Console.WriteLine($"TTF Font: {ttfFont.FontName} ({ttfFont.NumGlyphs} glyphs)");
            Console.WriteLine($"Glyph ID 65 (\"A\") exists: {glyphAExists}");
            if (glyphAExists)
                Console.WriteLine($"Glyph ID 65 width: {glyphAWidth}");
            Console.WriteLine($"Saved copy to: {ttfOutputPath}");
            Console.WriteLine($"OTF Font: {otfFont.FontName} ({otfFont.NumGlyphs} glyphs)");
            Console.WriteLine($"Glyph for \"{testChar}\" exists in OTF font: {otfHasGlyph}");

            // ---------- Write detailed info to output file ----------
            using (var writer = new StreamWriter(summaryOutputPath, false))
            {
                writer.WriteLine("TrueType Font Information");
                writer.WriteLine($"Path: {ttfInputPath}");
                writer.WriteLine($"Font Name: {ttfFont.FontName}");
                writer.WriteLine($"Number of Glyphs: {ttfFont.NumGlyphs}");
                writer.WriteLine($"Glyph ID 65 (\"A\") present: {glyphAExists}");
                if (glyphAExists)
                    writer.WriteLine($"Glyph ID 65 width: {glyphAWidth}");
                writer.WriteLine($"Saved copy: {ttfOutputPath}");
                writer.WriteLine();
                writer.WriteLine("OpenType Font Information");
                writer.WriteLine($"Path: {otfInputPath}");
                writer.WriteLine($"Font Name: {otfFont.FontName}");
                writer.WriteLine($"Number of Glyphs: {otfFont.NumGlyphs}");
                writer.WriteLine($"Glyph for \"{testChar}\" present: {otfHasGlyph}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
