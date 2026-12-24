using System;
using System.IO;
using System.Text;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        const string inputPath = "samples/Montserrat-Regular.woff2";
        const string outputPath = "output/latin-detection.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        try
        {
            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the WOFF2 font (treated as TTF with woff2 extension)
            var fontDef = new FontDefinition(
                FontType.TTF,
                new FontFileDefinition("woff2", new FileSystemStreamSource(inputPath))
            );

            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Prepare summary
            var sb = new StringBuilder();
            sb.AppendLine($"Font: {font.FontName} ({font.NumGlyphs} glyphs)");
            sb.AppendLine("Detected Latin symbols (U+0000..U+00FF):");

            GlyphId[] allGlyphIds = font.GetAllGlyphIds();
            bool anyFound = false;

            foreach (GlyphId gid in allGlyphIds)
            {
                uint unicode = font.Encoding.GidToUnicode(gid);
                if (unicode == 0) continue; // missing/notdef

                if (unicode <= 0x00FF)
                {
                    anyFound = true;
                    string character = unicode <= 0xFFFF
                        ? ((char)unicode).ToString()
                        : char.ConvertFromUtf32((int)unicode);
                    uint gidValue = gid.ToGlyphUInt32Id().Value;
                    sb.AppendLine($"U+{unicode:X4} '{character}' -> GlyphId {gidValue}");
                }
            }

            if (!anyFound)
            {
                sb.AppendLine("None");
            }

            // Write summary to file
            File.WriteAllText(outputPath, sb.ToString(), Encoding.UTF8);

            // Print summary to console
            Console.WriteLine(sb.ToString());
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
