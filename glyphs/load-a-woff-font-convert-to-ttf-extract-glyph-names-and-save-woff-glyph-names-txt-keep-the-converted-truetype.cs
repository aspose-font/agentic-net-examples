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
            // Hard‑coded paths
            string woffInputPath = "samples/Montserrat-Regular.woff";
            string woffOutputTxtPath = "output/woff_glyph_names.txt";
            string localFontPath = "samples/SourceCodePro-Regular.otf";

            // Verify input files exist
            if (!File.Exists(woffInputPath))
            {
                Console.Error.WriteLine($"File not found: {woffInputPath}");
                Environment.ExitCode = 1;
                return;
            }
            if (!File.Exists(localFontPath))
            {
                Console.Error.WriteLine($"File not found: {localFontPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(woffOutputTxtPath));

            // Load WOFF font (treated as TTF with "woff" extension)
            var woffDef = new FontDefinition(FontType.TTF, "woff", new FileSystemStreamSource(woffInputPath));
            Font woffFont = Font.Open(woffDef);
            if (woffFont == null)
            {
                Console.Error.WriteLine("Failed to open WOFF font.");
                Environment.ExitCode = 1;
                return;
            }

            // Convert to TTF
            Font ttfFont = woffFont.Convert(FontType.TTF);
            if (ttfFont == null)
            {
                Console.Error.WriteLine("Failed to convert WOFF to TTF.");
                Environment.ExitCode = 1;
                return;
            }

            // Extract glyph identifiers / names and write to text file
            GlyphId[] glyphIds = ttfFont.GetAllGlyphIds() ?? Array.Empty<GlyphId>();
            using (var writer = new StreamWriter(woffOutputTxtPath))
            {
                foreach (var gid in glyphIds)
                {
                    string line;
                    if (ttfFont.Encoding != null)
                    {
                        uint unicode = ttfFont.Encoding.GidToUnicode(gid);
                        line = unicode != 0 ? char.ConvertFromUtf32((int)unicode) : gid.ToString();
                    }
                    else
                    {
                        line = gid.ToString();
                    }
                    writer.WriteLine(line);
                }
            }

            // Load a second local font for inspection
            var localDef = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(localFontPath));
            Font localFont = Font.Open(localDef);
            if (localFont == null)
            {
                Console.Error.WriteLine("Failed to open local OTF font.");
                Environment.ExitCode = 1;
                return;
            }

            // Attempt to get glyphs for a sample text
            string sampleText = "Hello, World!";
            GlyphId[] textGlyphIds = localFont.GetGlyphsForText(sampleText);
            bool missingGlyphs = textGlyphIds == null || textGlyphIds.Length < sampleText.Length;

            // Summary output
            Console.WriteLine($"WOFF font \"{woffFont.FontName}\" loaded and converted to TTF.");
            Console.WriteLine($"Converted TTF contains {ttfFont.NumGlyphs} glyphs; identifiers saved to \"{woffOutputTxtPath}\".");
            Console.WriteLine($"Local font \"{localFont.FontName}\" inspected for sample text.");
            Console.WriteLine(missingGlyphs
                ? $"Some glyphs were missing for the text \"{sampleText}\"."
                : $"All glyphs were found for the text \"{sampleText}\".");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
