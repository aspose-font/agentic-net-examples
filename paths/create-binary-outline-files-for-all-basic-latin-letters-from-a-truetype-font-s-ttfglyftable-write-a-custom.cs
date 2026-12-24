using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.RenderingPath;
using Aspose.Font.Ttf;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded input font path
            string inputPath = "samples/Montserrat-Regular.ttf";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Load the font using a FontDefinition that includes the correct extension
            var fontDef = new FontDefinition(FontType.TTF, "ttf", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);

            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure the font has an encoding (required for character → glyph mapping)
            if (font.Encoding == null)
            {
                Console.Error.WriteLine("Font encoding is unavailable.");
                Environment.ExitCode = 1;
                return;
            }

            // Verify we are dealing with a TrueType font to access TtfGlyfTable
            if (font is not TtfFont ttfFont)
            {
                Console.Error.WriteLine("The selected font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            // Prepare output directory
            string outputDir = "output";
            Directory.CreateDirectory(outputDir);

            int processedCount = 0;

            // Process basic Latin letters: A‑Z and a‑z
            for (int code = 0x41; code <= 0x5A; code++) // Uppercase A‑Z
                ProcessCharacter((char)code, font, outputDir, ref processedCount);

            for (int code = 0x61; code <= 0x7A; code++) // Lowercase a‑z
                ProcessCharacter((char)code, font, outputDir, ref processedCount);

            Console.WriteLine($"Processed {processedCount} glyphs from \"{font.FontName}\". Files written to \"{outputDir}\".");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }

    static void ProcessCharacter(char ch, Font font, string outputDir, ref int count)
    {
        // Map character to glyph ID
        GlyphId gid = font.Encoding.DecodeToGid(ch);

        // Retrieve the glyph (may be null)
        Glyph glyph = font.GetGlyphById(gid);

        // Determine output file name (use Unicode code point to avoid illegal characters)
        string fileName = $"glyph_U+{((int)ch):X4}.bin";
        string outputPath = Path.Combine(outputDir, fileName);

        // Ensure the directory exists (unconditional per rules)
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        using (var stream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        using (var writer = new BinaryWriter(stream))
        {
            // If glyph or its path is missing/empty, write zero command count
            if (glyph == null || glyph.Path == null)
            {
                writer.Write(0); // command count
                return;
            }

            var segments = glyph.Path.Segments;
            if (segments == null || segments.Count == 0)
            {
                writer.Write(0);
                return;
            }

            var commandList = new List<Action<BinaryWriter>>();

            foreach (var seg in segments)
            {
                switch (seg)
                {
                    case MoveTo move:
                        commandList.Add(w =>
                        {
                            w.Write((byte)0); // MoveTo
                            w.Write(move.X);
                            w.Write(move.Y);
                        });
                        break;
                    case LineTo line:
                        commandList.Add(w =>
                        {
                            w.Write((byte)1); // LineTo
                            w.Write(line.X);
                            w.Write(line.Y);
                        });
                        break;
                    case CurveTo curve:
                        commandList.Add(w =>
                        {
                            w.Write((byte)2); // CurveTo
                            w.Write(curve.X1);
                            w.Write(curve.Y1);
                            w.Write(curve.X2);
                            w.Write(curve.Y2);
                            w.Write(curve.X3);
                            w.Write(curve.Y3);
                        });
                        break;
                    case ClosePath _:
                        commandList.Add(w =>
                        {
                            w.Write((byte)3); // ClosePath
                        });
                        break;
                    default:
                        // Unknown segment type – ignore
                        break;
                }
            }

            // Write command count followed by each command
            writer.Write(commandList.Count);
            foreach (var cmd in commandList)
                cmd(writer);
        }

        count++;
    }
}
