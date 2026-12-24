using System;
using System.IO;
using System.Xml.Linq;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.RenderingPath;

class Program
{
    static void Main()
    {
        string inputPath = "samples/Montserrat-Regular.ttf";
        string outputPath = "output/glyphs.xml";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            GlyphId[] glyphIds = font.GetAllGlyphIds() ?? Array.Empty<GlyphId>();

            var doc = new XDocument(new XElement("Glyphs"));

            foreach (GlyphId gid in glyphIds)
            {
                Glyph glyph = font.GetGlyphById(gid);
                if (glyph == null)
                    continue;

                var glyphElement = new XElement("Glyph",
                    new XAttribute("id", gid.ToString()));

                var metrics = new XElement("Metrics",
                    new XAttribute("widthX", glyph.WidthVectorX),
                    new XAttribute("widthY", glyph.WidthVectorY),
                    new XAttribute("leftSideBearingX", glyph.LeftSidebearingX),
                    new XAttribute("leftSideBearingY", glyph.LeftSidebearingY));
                glyphElement.Add(metrics);

                var outline = new XElement("Outline");
                var path = glyph.Path;
                if (path != null && path.Segments != null)
                {
                    foreach (var segment in path.Segments)
                    {
                        if (segment == null) continue;

                        switch (segment)
                        {
                            case MoveTo moveTo:
                                outline.Add(new XElement("MoveTo",
                                    new XAttribute("x", moveTo.X),
                                    new XAttribute("y", moveTo.Y)));
                                break;
                            case LineTo lineTo:
                                outline.Add(new XElement("LineTo",
                                    new XAttribute("x", lineTo.X),
                                    new XAttribute("y", lineTo.Y)));
                                break;
                            case CurveTo curveTo:
                                outline.Add(new XElement("CurveTo",
                                    new XAttribute("x1", curveTo.X1),
                                    new XAttribute("y1", curveTo.Y1),
                                    new XAttribute("x2", curveTo.X2),
                                    new XAttribute("y2", curveTo.Y2),
                                    new XAttribute("x3", curveTo.X3),
                                    new XAttribute("y3", curveTo.Y3)));
                                break;
                            case ClosePath:
                                outline.Add(new XElement("ClosePath"));
                                break;
                        }
                    }
                }

                glyphElement.Add(outline);
                doc.Root.Add(glyphElement);
            }

            doc.Save(outputPath);
            Console.WriteLine($"{font.FontName} ({glyphIds.Length} glyphs) saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
