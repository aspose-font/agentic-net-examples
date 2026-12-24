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
            // ---------- Load WOFF font and export metrics ----------
            string woffInputPath = "samples/Montserrat-Regular.woff";
            if (!File.Exists(woffInputPath))
            {
                Console.Error.WriteLine($"File not found: {woffInputPath}");
                Environment.ExitCode = 1;
                return;
            }

            string woffMetricsOutput = "output/woff_metrics.csv";
            Directory.CreateDirectory(Path.GetDirectoryName(woffMetricsOutput));

            var woffDef = new FontDefinition(FontType.TTF, "woff", new FileSystemStreamSource(woffInputPath));
            Font woffFont = Font.Open(woffDef);
            var metrics = woffFont.Metrics;

            var metricProps = metrics.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public);
            using (var writer = new StreamWriter(woffMetricsOutput))
            {
                // Header
                for (int i = 0; i < metricProps.Length; i++)
                {
                    writer.Write(metricProps[i].Name);
                    if (i < metricProps.Length - 1) writer.Write(",");
                }
                writer.WriteLine();

                // Values
                for (int i = 0; i < metricProps.Length; i++)
                {
                    object val = metricProps[i].GetValue(metrics);
                    writer.Write(val?.ToString() ?? string.Empty);
                    if (i < metricProps.Length - 1) writer.Write(",");
                }
                writer.WriteLine();
            }

            Console.WriteLine($"WOFF metrics saved to {woffMetricsOutput} (Font: {woffFont.FontName})");

            // ---------- Load another font, detect missing glyphs ----------
            string otherInputPath = "samples/SourceCodePro-Regular.otf";
            if (!File.Exists(otherInputPath))
            {
                Console.Error.WriteLine($"File not found: {otherInputPath}");
                Environment.ExitCode = 1;
                return;
            }

            string missingGlyphsOutput = "output/missing_glyphs.txt";
            Directory.CreateDirectory(Path.GetDirectoryName(missingGlyphsOutput));

            var otherDef = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(otherInputPath));
            Font otherFont = Font.Open(otherDef);

            GlyphId[] allGlyphIds = otherFont.GetAllGlyphIds();
            using (var writer = new StreamWriter(missingGlyphsOutput))
            {
                foreach (var gid in allGlyphIds)
                {
                    Glyph glyph = otherFont.GetGlyphById(gid);
                    if (glyph == null)
                    {
                        writer.WriteLine(gid.ToString());
                    }
                }
            }

            Console.WriteLine($"Missing glyph IDs written to {missingGlyphsOutput} (Font: {otherFont.FontName})");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
