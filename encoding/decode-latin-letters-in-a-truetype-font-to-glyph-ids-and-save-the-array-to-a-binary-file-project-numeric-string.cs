using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Ttf;
using Aspose.Font.TtfHelpers;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded input and output paths
            string inputPath = "samples/Montserrat-Regular.ttf";
            string outputPath = "output/latin_glyph_ids.bin";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the TrueType font
            var fontDef = new FontDefinition(
                FontType.TTF,
                new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath))
            );

            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Prepare Latin letters (A‑Z, a‑z)
            string latinLetters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";

            var glyphIdValues = new List<uint>();

            foreach (char ch in latinLetters)
            {
                uint unicode = ch;
                GlyphId gid = font.Encoding.UnicodeToGid(unicode);
                uint numericId = 0; // 0 will represent missing/notdef

                if (gid != null)
                {
                    var uintId = gid.ToGlyphUInt32Id();
                    if (uintId != null)
                    {
                        numericId = uintId.Value;
                    }
                }

                glyphIdValues.Add(numericId);
            }

            // Write glyph IDs to binary file
            using (var fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            using (var bw = new BinaryWriter(fs))
            {
                foreach (uint id in glyphIdValues)
                {
                    bw.Write(id);
                }
            }

            // Summary output
            Console.WriteLine($"Font '{font.FontName}' ({font.NumGlyphs} glyphs) processed.");
            Console.WriteLine($"Latin glyph IDs saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
