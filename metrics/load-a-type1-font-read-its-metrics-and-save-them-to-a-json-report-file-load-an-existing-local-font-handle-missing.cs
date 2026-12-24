using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        try
        {
            // ---------- Load a Type1 (CFF) font and save its metrics ----------
            string type1InputPath = "samples/Montserrat-Regular.cff";
            if (!File.Exists(type1InputPath))
            {
                Console.Error.WriteLine($"File not found: {type1InputPath}");
                Environment.ExitCode = 1;
                return;
            }

            string type1ReportPath = "output/type1_metrics.json";
            Directory.CreateDirectory(Path.GetDirectoryName(type1ReportPath));

            var type1Def = new FontDefinition(FontType.CFF, new FontFileDefinition("cff", new FileSystemStreamSource(type1InputPath)));
            Font type1Font = Font.Open(type1Def);
            if (type1Font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {type1InputPath}");
                Environment.ExitCode = 1;
                return;
            }

            var m = type1Font.Metrics;
            var metricsObj = new
            {
                FontName = type1Font.FontName,
                NumGlyphs = type1Font.NumGlyphs,
                Ascender = m.Ascender,
                Descender = m.Descender,
                TypoAscender = m.TypoAscender,
                TypoDescender = m.TypoDescender,
                UnitsPerEM = m.UnitsPerEM
            };
            string jsonMetrics = JsonSerializer.Serialize(metricsObj, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(type1ReportPath, jsonMetrics);

            // ---------- Load an existing local font, handle missing glyphs ----------
            string localInputPath = "samples/SourceCodePro-Regular.otf";
            if (!File.Exists(localInputPath))
            {
                Console.Error.WriteLine($"File not found: {localInputPath}");
                Environment.ExitCode = 1;
                return;
            }

            string glyphReportPath = "output/glyph_report.json";
            Directory.CreateDirectory(Path.GetDirectoryName(glyphReportPath));

            var localDef = new FontDefinition(FontType.OTF, new FontFileDefinition("otf", new FileSystemStreamSource(localInputPath)));
            Font localFont = Font.Open(localDef);
            if (localFont == null)
            {
                Console.Error.WriteLine($"Failed to open font: {localInputPath}");
                Environment.ExitCode = 1;
                return;
            }

            string sampleText = "Hello, 世界!";
            GlyphId[] textGlyphIds = localFont.GetGlyphsForText(sampleText);
            var glyphInfoList = new List<object>();
            foreach (var gid in textGlyphIds)
            {
                if (gid == null)
                {
                    glyphInfoList.Add(new { GlyphId = (uint?)null, Unicode = (uint?)null, Missing = true });
                }
                else
                {
                    uint unicode = localFont.Encoding.GidToUnicode(gid);
                    uint numericId = gid.ToGlyphUInt32Id().Value;
                    glyphInfoList.Add(new { GlyphId = numericId, Unicode = unicode, Missing = false });
                }
            }

            var glyphReportObj = new
            {
                FontName = localFont.FontName,
                Text = sampleText,
                Glyphs = glyphInfoList
            };
            string jsonGlyphReport = JsonSerializer.Serialize(glyphReportObj, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(glyphReportPath, jsonGlyphReport);

            // ---------- Summary ----------
            Console.WriteLine($"Processed Type1 font: {type1Font.FontName} ({type1Font.NumGlyphs} glyphs), metrics saved to {type1ReportPath}");
            Console.WriteLine($"Processed font: {localFont.FontName}, glyph report saved to {glyphReportPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
