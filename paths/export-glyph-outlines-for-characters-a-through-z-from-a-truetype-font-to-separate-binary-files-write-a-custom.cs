using System;
using System.IO;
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
        try
        {
            // Hardcoded input and output paths
            string inputPath = "samples/Montserrat-Regular.ttf";
            string outputFolder = "output";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(outputFolder);

            // Load the TrueType font
            var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Print basic font info
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs)");

            // Export glyph outlines for characters A-Z
            for (char ch = 'A'; ch <= 'Z'; ch++)
            {
                // Determine glyph id for the character
                GlyphId gid = font.Encoding.DecodeToGid(ch);
                Glyph glyph = font.GetGlyphById(gid);

                // Prepare output file path
                string outputPath = Path.Combine(outputFolder, $"{ch}.bin");
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (var fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                using (var writer = new BinaryWriter(fs))
                {
                    if (glyph != null && glyph.Path != null && glyph.Path.Segments.Count > 0)
                    {
                        foreach (var segment in glyph.Path.Segments)
                        {
                            switch (segment)
                            {
                                case MoveTo move:
                                    writer.Write((byte)0); // MoveTo command
                                    writer.Write(move.X);
                                    writer.Write(move.Y);
                                    break;
                                case LineTo line:
                                    writer.Write((byte)1); // LineTo command
                                    writer.Write(line.X);
                                    writer.Write(line.Y);
                                    break;
                                case CurveTo curve:
                                    writer.Write((byte)2); // CurveTo command
                                    writer.Write(curve.X1);
                                    writer.Write(curve.Y1);
                                    writer.Write(curve.X2);
                                    writer.Write(curve.Y2);
                                    writer.Write(curve.X3);
                                    writer.Write(curve.Y3);
                                    break;
                                case ClosePath:
                                    writer.Write((byte)3); // ClosePath command
                                    break;
                                default:
                                    // Unknown segment type; ignore
                                    break;
                            }
                        }
                    }
                    // Empty file written if glyph is null or has no path
                }
            }

            Console.WriteLine($"Exported glyph outlines for A-Z to folder: {outputFolder}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
