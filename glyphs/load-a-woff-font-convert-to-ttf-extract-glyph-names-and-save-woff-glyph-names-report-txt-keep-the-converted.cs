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
            // Hardcoded input and output paths
            string woffPath = "samples/Montserrat-Regular.woff";
            string reportPath = "output/woff_glyph_names_report.txt";

            // Verify input file exists
            if (!File.Exists(woffPath))
            {
                Console.Error.WriteLine($"File not found: {woffPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(reportPath));

            // Load WOFF font using a FontDefinition with correct extension
            var woffDefinition = new FontDefinition(
                FontType.TTF,
                new FontFileDefinition("woff", new FileSystemStreamSource(woffPath))
            );

            Font loadedFont = Font.Open(woffDefinition);
            if (loadedFont == null)
            {
                Console.Error.WriteLine($"Failed to open font: {woffPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Convert to TrueType (TTF) if not already; keep in memory
            Font ttfFont = loadedFont.Convert(FontType.TTF);
            if (ttfFont == null)
            {
                Console.Error.WriteLine($"Failed to convert font to TTF: {woffPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Extract all glyph IDs
            GlyphId[] glyphIds = ttfFont.GetAllGlyphIds() ?? Array.Empty<GlyphId>();

            // Prepare report lines
            var lines = new System.Collections.Generic.List<string>();
            lines.Add($"Glyph report for font: {Path.GetFileName(woffPath)}");
            lines.Add($"Total glyphs: {glyphIds.Length}");
            lines.Add(string.Empty);
            lines.Add("Id\tUnicode\tCharacter");

            foreach (var gid in glyphIds)
            {
                // Numeric glyph identifier
                ulong numericId = 0;
                try
                {
                    numericId = gid.ToGlyphUInt32Id().Value;
                }
                catch
                {
                    // Fallback if conversion method unavailable
                }

                string unicodeHex = "N/A";
                string character = "";

                if (ttfFont.Encoding != null)
                {
                    uint unicode = ttfFont.Encoding.GidToUnicode(gid);
                    if (unicode != 0)
                    {
                        unicodeHex = $"U+{unicode:X4}";
                        try
                        {
                            character = char.ConvertFromUtf32((int)unicode);
                        }
                        catch
                        {
                            character = "";
                        }
                    }
                    else
                    {
                        unicodeHex = "None";
                    }
                }
                else
                {
                    unicodeHex = "NoEncoding";
                }

                lines.Add($"{numericId}\t{unicodeHex}\t{character}");
            }

            // Write report to file
            File.WriteAllLines(reportPath, lines);

            // Summary output
            Console.WriteLine($"Processed {glyphIds.Length} glyphs from {Path.GetFileName(woffPath)} and saved report to {reportPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
