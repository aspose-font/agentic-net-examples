using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

namespace FontReportApp
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Input paths
                string ttfPath = "samples/Montserrat-Regular.ttf";
                string otfPath = "samples/SourceCodePro-Regular.otf";

                // Verify input files
                if (!File.Exists(ttfPath))
                {
                    Console.Error.WriteLine($"File not found: {ttfPath}");
                    Environment.ExitCode = 1;
                    return;
                }
                if (!File.Exists(otfPath))
                {
                    Console.Error.WriteLine($"File not found: {otfPath}");
                    Environment.ExitCode = 1;
                    return;
                }

                // Output path
                string outputPath = "output/font_report.json";
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                // Load TrueType font
                var ttfDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(ttfPath)));
                Font ttfFont = Font.Open(ttfDef);
                if (ttfFont == null)
                {
                    Console.Error.WriteLine("Failed to open TrueType font.");
                    Environment.ExitCode = 1;
                    return;
                }

                // Load secondary font for glyph extraction
                var otfDef = new FontDefinition(FontType.OTF, new FontFileDefinition("otf", new FileSystemStreamSource(otfPath)));
                Font otfFont = Font.Open(otfDef);
                if (otfFont == null)
                {
                    Console.Error.WriteLine("Failed to open secondary font.");
                    Environment.ExitCode = 1;
                    return;
                }

                // Gather metrics from TrueType font
                var metrics = ttfFont.Metrics;
                double typoAscender = metrics.TypoAscender;
                double typoDescender = metrics.TypoDescender;
                uint unitsPerEm = metrics.UnitsPerEM;

                // Extract glyph information from secondary font
                string sampleText = "Hello, World!";
                GlyphId[] glyphIds = otfFont.GetGlyphsForText(sampleText);
                var glyphInfos = new List<GlyphInfo>();
                if (glyphIds != null)
                {
                    foreach (var gid in glyphIds)
                    {
                        Glyph glyph = otfFont.GetGlyphById(gid);
                        bool missing = glyph == null;
                        uint numericId = gid.ToGlyphUInt32Id().Value;
                        uint unicodeCode = otfFont.Encoding.GidToUnicode(gid);
                        string unicodeChar = char.ConvertFromUtf32((int)unicodeCode);
                        glyphInfos.Add(new GlyphInfo
                        {
                            GlyphId = numericId,
                            Unicode = unicodeChar,
                            Missing = missing
                        });
                    }
                }

                // Build report object
                var report = new Report
                {
                    FontName = ttfFont.FontName,
                    NumGlyphs = ttfFont.NumGlyphs,
                    TypoAscender = typoAscender,
                    TypoDescender = typoDescender,
                    UnitsPerEM = unitsPerEm,
                    Glyphs = glyphInfos
                };

                // Serialize to JSON
                var json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(outputPath, json);

                // Summary
                Console.WriteLine($"Font '{ttfFont.FontName}' processed. Report saved to {outputPath}");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
                Environment.ExitCode = 1;
            }
        }

        class Report
        {
            public string FontName { get; set; }
            public int NumGlyphs { get; set; }
            public double TypoAscender { get; set; }
            public double TypoDescender { get; set; }
            public uint UnitsPerEM { get; set; }
            public List<GlyphInfo> Glyphs { get; set; }
        }

        class GlyphInfo
        {
            public uint GlyphId { get; set; }
            public string Unicode { get; set; }
            public bool Missing { get; set; }
        }
    }
}
