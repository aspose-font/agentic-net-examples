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
        try
        {
            // Input and output paths
            string cffPath = "samples/Montserrat-Regular.cff";
            string otfPath = "samples/SourceCodePro-Regular.otf";
            string outputGlyphNamesPath = "output/type1_glyph_names.txt";

            // Verify input files exist
            if (!File.Exists(cffPath))
            {
                Console.Error.WriteLine($"File not found: {cffPath}");
                Environment.ExitCode = 1;
                return;
            }
            if (!File.Exists(otfPath))
            {
                Console.Error.WriteLine($"File not found: {otfPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputGlyphNamesPath));

            // Load CFF font (treated as Type‑1 equivalent) and convert to TTF
            var cffDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(cffPath));
            Font cffFont = Font.Open(cffDef);
            if (cffFont == null)
            {
                Console.Error.WriteLine("Failed to open CFF font.");
                Environment.ExitCode = 1;
                return;
            }

            Font ttfFont = cffFont.Convert(FontType.TTF);
            if (ttfFont == null)
            {
                Console.Error.WriteLine("Failed to convert CFF font to TTF.");
                Environment.ExitCode = 1;
                return;
            }

            // Extract glyph information
            GlyphId[] glyphIds = ttfFont.GetAllGlyphIds() ?? Array.Empty<GlyphId>();
            var lines = new System.Collections.Generic.List<string>();
            foreach (var gid in glyphIds)
            {
                string glyphIdStr = gid.ToString();
                string unicodeStr = "None";
                if (ttfFont.Encoding != null)
                {
                    uint code = ttfFont.Encoding.GidToUnicode(gid);
                    if (code != 0)
                    {
                        string ch = char.ConvertFromUtf32((int)code);
                        unicodeStr = $"U+{code:X4} '{ch}'";
                    }
                }
                lines.Add($"GlyphId: {glyphIdStr} Unicode: {unicodeStr}");
            }

            File.WriteAllLines(outputGlyphNamesPath, lines);

            // Load an existing OTF font and process sample text
            var otfDef = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(otfPath));
            Font otfFont = Font.Open(otfDef);
            if (otfFont == null)
            {
                Console.Error.WriteLine("Failed to open OTF font.");
                Environment.ExitCode = 1;
                return;
            }

            string sampleText = "Hello, World!";
            GlyphId[] textGlyphs = otfFont.GetGlyphsForText(sampleText) ?? Array.Empty<GlyphId>();
            int missingCount = 0;
            foreach (var gid in textGlyphs)
            {
                bool hasMapping = false;
                if (otfFont.Encoding != null)
                {
                    uint code = otfFont.Encoding.GidToUnicode(gid);
                    hasMapping = code != 0;
                }
                if (!hasMapping)
                {
                    missingCount++;
                }
            }

            // Summary output
            Console.WriteLine($"CFF font loaded and converted to TTF. Glyph count: {glyphIds.Length}");
            Console.WriteLine($"Glyph names saved to: {outputGlyphNamesPath}");
            Console.WriteLine($"OTF font loaded. Processed text \"{sampleText}\" with {missingCount} missing glyph(s).");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
