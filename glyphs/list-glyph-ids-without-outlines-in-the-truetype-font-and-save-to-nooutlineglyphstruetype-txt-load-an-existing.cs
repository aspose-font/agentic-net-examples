using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        const string inputPath = "samples/Montserrat-Regular.ttf";
        const string outputPath = "output/NoOutlineGlyphsTrueType.txt";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            GlyphId[] allIds = font.GetAllGlyphIds() ?? Array.Empty<GlyphId>();
            var noOutlineIds = new System.Collections.Generic.List<string>();

            foreach (var gid in allIds)
            {
                Glyph glyph = font.GetGlyphById(gid);
                if (glyph == null)
                    continue;

                // Assume GlyphData.IsEmpty indicates lack of outline.
                bool hasOutline = true;
                var glyphDataProp = glyph.GetType().GetProperty("GlyphData");
                if (glyphDataProp != null)
                {
                    var glyphData = glyphDataProp.GetValue(glyph);
                    if (glyphData != null)
                    {
                        var isEmptyProp = glyphData.GetType().GetProperty("IsEmpty");
                        if (isEmptyProp != null)
                        {
                            var isEmptyVal = isEmptyProp.GetValue(glyphData);
                            if (isEmptyVal is bool isEmpty)
                                hasOutline = !isEmpty;
                        }
                    }
                }

                if (!hasOutline)
                    noOutlineIds.Add(gid.ToString());
            }

            File.WriteAllLines(outputPath, noOutlineIds);
            Console.WriteLine($"Found {noOutlineIds.Count} glyphs without outlines in \"{font.FontName}\". Saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
