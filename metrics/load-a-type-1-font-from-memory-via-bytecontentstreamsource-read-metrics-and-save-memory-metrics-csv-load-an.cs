using System;
using System.IO;
using System.Reflection;
using Aspose.Font;
using Aspose.Font.Glyphs;
using Aspose.Font.Sources;
using Aspose.Font.TtfHelpers;

class Program
{
    static void Main()
    {
        // Hardcoded input and output paths
        string type1InputPath = "samples/Montserrat-Regular.cff";
        string localFontPath = "samples/SourceCodePro-Regular.otf";
        string metricsOutputPath = "output/memory_metrics.csv";
        string missingGlyphsOutputPath = "output/missing_glyphs.csv";

        try
        {
            // Input file existence checks
            if (!File.Exists(type1InputPath))
            {
                Console.Error.WriteLine($"File not found: {type1InputPath}");
                Environment.ExitCode = 1;
                return;
            }
            if (!File.Exists(localFontPath))
            {
                Console.Error.WriteLine($"File not found: {localFontPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directories exist
            Directory.CreateDirectory(Path.GetDirectoryName(metricsOutputPath));
            Directory.CreateDirectory(Path.GetDirectoryName(missingGlyphsOutputPath));

            // -------------------------------------------------
            // Part 1: Load a CFF (treated as Type‑1) font from memory,
            // read its metrics and save to CSV.
            // -------------------------------------------------
            byte[] type1Data = File.ReadAllBytes(type1InputPath);
            var byteSource = new ByteContentStreamSource(type1Data);
            var fileDef = new FontFileDefinition("cff", byteSource);
            var fontDef = new FontDefinition(FontType.CFF, fileDef);
            Font type1Font = Font.Open(fontDef);

            var metrics = type1Font.Metrics;
            var metricProps = metrics.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
            using (var writer = new StreamWriter(metricsOutputPath))
            {
                writer.WriteLine("Property,Value");
                foreach (var prop in metricProps)
                {
                    object val = prop.GetValue(metrics);
                    string valStr = val?.ToString()?.Replace(",", ";");
                    writer.WriteLine($"{prop.Name},{valStr}");
                }
            }
            Console.WriteLine($"Metrics extracted from '{type1InputPath}' and saved to '{metricsOutputPath}'.");

            // -------------------------------------------------
            // Part 2: Load a local font, check for missing glyphs,
            // and project plain values to CSV.
            // -------------------------------------------------
            Font localFont = Font.Open(FontType.OTF, localFontPath);

            // Sample text containing characters that may be missing
            string sampleText = "Hello, World! こんにちは";

            GlyphId[] glyphIds = localFont.GetGlyphsForText(sampleText);
            using (var writer = new StreamWriter(missingGlyphsOutputPath))
            {
                writer.WriteLine("Character,CodePoint,GlyphId,IsMissing");
                int index = 0;
                foreach (var ch in sampleText)
                {
                    uint codePoint = (uint)char.ConvertToUtf32(sampleText, index);
                    int charLength = char.IsHighSurrogate(ch) && index + 1 < sampleText.Length && char.IsLowSurrogate(sampleText[index + 1]) ? 2 : 1;

                    GlyphId? gid = (index / charLength) < glyphIds.Length ? glyphIds[index / charLength] : (GlyphId?)null;
                    bool isMissing = gid == null;
                    string gidStr = gid?.ToString() ?? "";
                    writer.WriteLine($"{ch},{codePoint},{gidStr},{isMissing}");
                    index += charLength;
                }
            }
            Console.WriteLine($"Glyph analysis for '{localFontPath}' saved to '{missingGlyphsOutputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
