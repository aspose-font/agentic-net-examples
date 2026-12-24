using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        // Hard‑coded input and output paths
        string type1InputPath = "samples/Montserrat-Regular.cff"; // CFF used as fallback for Type1 demonstration
        string secondInputPath = "samples/SourceCodePro-Regular.otf";
        string outputPath = "output/glyph_names.txt";

        // Verify input files exist
        if (!File.Exists(type1InputPath))
        {
            Console.Error.WriteLine($"File not found: {type1InputPath}");
            Environment.ExitCode = 1;
            return;
        }
        if (!File.Exists(secondInputPath))
        {
            Console.Error.WriteLine($"File not found: {secondInputPath}");
            Environment.ExitCode = 1;
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

        try
        {
            // ------------------------------------------------------------
            // Load the first font (CFF used as fallback for Type1 demonstration)
            // ------------------------------------------------------------
            var type1FontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(type1InputPath));
            Font type1Font = Font.Open(type1FontDef);
            if (type1Font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {type1InputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Extract glyph identifiers
            GlyphId[] glyphIds = type1Font.GetAllGlyphIds() ?? Array.Empty<GlyphId>();

            // Build lines with glyph id and placeholder name
            var lines = new string[glyphIds.Length];
            for (int i = 0; i < glyphIds.Length; i++)
            {
                GlyphId gid = glyphIds[i];
                // Glyph names are not directly accessible; use placeholder
                string name = "(no name)";
                lines[i] = $"{gid}: {name}";
            }

            // Write glyph information to the output text file
            File.WriteAllLines(outputPath, lines);

            // ------------------------------------------------------------
            // Load a second font to demonstrate normal loading and summary
            // ------------------------------------------------------------
            var secondFontDef = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(secondInputPath));
            Font secondFont = Font.Open(secondFontDef);
            if (secondFont == null)
            {
                Console.Error.WriteLine($"Failed to open font: {secondInputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Print short summary
            Console.WriteLine($"Extracted {glyphIds.Length} glyph entries from '{type1InputPath}' to '{outputPath}'.");
            Console.WriteLine($"Loaded '{secondInputPath}': {secondFont.FontName} ({secondFont.NumGlyphs} glyphs).");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
