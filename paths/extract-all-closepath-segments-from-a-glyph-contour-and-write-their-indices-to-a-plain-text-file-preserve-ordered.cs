using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.RenderingPath;
using Aspose.Font.TtfHelpers;
using Aspose.Font.Ttf;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        const string inputPath = "samples/SourceCodePro-Regular.otf";
        const string outputPath = "output/closepath_indices.txt";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var fontDef = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            GlyphId[] glyphIds = font.GetAllGlyphIds() ?? Array.Empty<GlyphId>();
            var lines = new List<string>();

            foreach (GlyphId gid in glyphIds)
            {
                Glyph glyph = font.GetGlyphById(gid);
                if (glyph == null)
                {
                    lines.Add($"Glyph {gid}: (missing)");
                    continue;
                }

                var path = glyph.Path;
                if (path == null || path.Segments.Count == 0)
                {
                    lines.Add($"Glyph {gid}: []");
                    continue;
                }

                var segments = path.Segments;
                var closeIndices = new List<int>();
                for (int i = 0; i < segments.Count; i++)
                {
                    if (segments[i] is ClosePath)
                    {
                        closeIndices.Add(i);
                    }
                }

                string indicesText = closeIndices.Count > 0 ? string.Join(",", closeIndices) : "";
                lines.Add($"Glyph {gid}: [{indicesText}]");
            }

            File.WriteAllLines(outputPath, lines);

            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) processed. Results written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
