using System;
using System.IO;
using System.Text;
using Aspose.Font;
using Aspose.Font.Sources;

class Program
{
    static void Main()
    {
        try
        {
            // ---------- Part 1: Load TrueType font from byte array ----------
            string ttfPath = "samples/Montserrat-Regular.ttf";
            if (!File.Exists(ttfPath))
            {
                Console.Error.WriteLine($"File not found: {ttfPath}");
                Environment.ExitCode = 1;
                return;
            }

            byte[] ttfBytes = File.ReadAllBytes(ttfPath);
            var byteSource = new ByteContentStreamSource(ttfBytes);
            var ttfDef = new FontDefinition(FontType.TTF, "ttf", byteSource);
            Font fontFromBytes = Font.Open(ttfDef);
            if (fontFromBytes == null)
            {
                Console.Error.WriteLine("Failed to open font from byte array.");
                Environment.ExitCode = 1;
                return;
            }

            int glyphCount = fontFromBytes.NumGlyphs;
            string outputCountPath = "output/ttfGlyphCount.txt";
            Directory.CreateDirectory(Path.GetDirectoryName(outputCountPath));
            File.WriteAllText(outputCountPath, $"Glyph count: {glyphCount}");

            Console.WriteLine($"Loaded '{fontFromBytes.FontName}' from byte array with {glyphCount} glyphs. Count written to {outputCountPath}.");

            // ---------- Part 2: Load existing local font and process glyphs ----------
            string localFontPath = "samples/SourceCodePro-Regular.otf";
            if (!File.Exists(localFontPath))
            {
                Console.Error.WriteLine($"File not found: {localFontPath}");
                Environment.ExitCode = 1;
                return;
            }

            var localDef = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(localFontPath));
            Font localFont = Font.Open(localDef);
            if (localFont == null)
            {
                Console.Error.WriteLine("Failed to open local font.");
                Environment.ExitCode = 1;
                return;
            }

            string sampleText = "Hello, 世界!"; // includes characters that may be missing
            var glyphIds = localFont.GetGlyphsForText(sampleText) ?? Array.Empty<Aspose.Font.Glyphs.GlyphId>();
            var sb = new StringBuilder();
            sb.AppendLine($"Font: {localFont.FontName}");
            sb.AppendLine($"Text: {sampleText}");
            sb.AppendLine("Glyphs:");
            foreach (var gid in glyphIds)
            {
                var glyph = localFont.GetGlyphById(gid);
                if (glyph == null)
                {
                    sb.AppendLine($"  GlyphId {gid} -> missing glyph");
                    continue;
                }

                uint? unicode = null;
                if (localFont.Encoding != null)
                {
                    try
                    {
                        unicode = localFont.Encoding.GidToUnicode(gid);
                    }
                    catch { /* ignore encoding errors */ }
                }

                string unicodeStr = unicode.HasValue ? $"U+{unicode.Value:X4}" : "N/A";
                sb.AppendLine($"  GlyphId {gid} -> {unicodeStr}");
            }

            string outputGlyphInfoPath = "output/glyphInfo.txt";
            Directory.CreateDirectory(Path.GetDirectoryName(outputGlyphInfoPath));
            File.WriteAllText(outputGlyphInfoPath, sb.ToString());

            Console.WriteLine($"Processed glyphs for '{localFont.FontName}'. Details written to {outputGlyphInfoPath}.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
