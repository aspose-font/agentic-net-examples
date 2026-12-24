using System;
using System.IO;
using System.Reflection;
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
            string woffInputPath = "samples/Montserrat-Regular.woff";
            string woffCsvPath = "output/woff_metrics.csv";
            string fontInputPath = "samples/SourceCodePro-Regular.otf";
            string glyphCsvPath = "output/font_glyphs.csv";

            // Verify input files
            if (!File.Exists(woffInputPath))
            {
                Console.Error.WriteLine($"File not found: {woffInputPath}");
                Environment.ExitCode = 1;
                return;
            }
            if (!File.Exists(fontInputPath))
            {
                Console.Error.WriteLine($"File not found: {fontInputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directories exist
            Directory.CreateDirectory(Path.GetDirectoryName(woffCsvPath));
            Directory.CreateDirectory(Path.GetDirectoryName(glyphCsvPath));

            // ---------- Load WOFF font and write metrics ----------
            var woffFileDef = new FontFileDefinition("woff", new FileSystemStreamSource(woffInputPath));
            var woffFontDef = new FontDefinition(FontType.TTF, woffFileDef);
            Font woffFont = Font.Open(woffFontDef);
            IFontMetrics metrics = woffFont.Metrics;

            using (var writer = new StreamWriter(woffCsvPath))
            {
                writer.WriteLine("Metric,Value");
                PropertyInfo[] props = metrics.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public);
                foreach (var prop in props)
                {
                    object val = prop.GetValue(metrics);
                    writer.WriteLine($"{prop.Name},{val}");
                }
            }

            // ---------- Load another font and write glyph information ----------
            var fontFileDef = new FontFileDefinition("otf", new FileSystemStreamSource(fontInputPath));
            var fontDef = new FontDefinition(FontType.OTF, fontFileDef);
            Font font = Font.Open(fontDef);

            GlyphId[] allGlyphIds = font.GetAllGlyphIds();

            using (var writer = new StreamWriter(glyphCsvPath))
            {
                writer.WriteLine("GlyphId,Unicode");
                foreach (GlyphId gid in allGlyphIds)
                {
                    // Skip missing glyphs
                    var glyph = font.GetGlyphById(gid);
                    if (glyph == null)
                        continue;

                    uint numericId = gid.ToGlyphUInt32Id().Value;
                    uint unicode = font.Encoding.GidToUnicode(gid);
                    string unicodeStr = char.ConvertFromUtf32((int)unicode);
                    writer.WriteLine($"{numericId},\"{unicodeStr}\"");
                }
            }

            // Summary
            Console.WriteLine($"WOFF metrics saved to: {woffCsvPath}");
            Console.WriteLine($"Glyph list saved to: {glyphCsvPath} (processed {allGlyphIds.Length} glyph IDs)");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
