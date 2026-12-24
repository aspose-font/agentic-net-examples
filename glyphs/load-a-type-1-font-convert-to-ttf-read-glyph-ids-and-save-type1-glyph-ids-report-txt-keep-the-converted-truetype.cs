using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        try
        {
            // Output report path
            string outputPath = "output/type1_glyph_ids_report.txt";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Attempt to locate a Type1 font sample (none available in the provided set)
            // Since no .pfa or .pfb files are present, we cannot demonstrate Type1 loading/conversion.
            Console.WriteLine("No Type1 font sample available; skipping Type1 load and conversion.");

            // Load an existing CFF font to demonstrate glyph ID extraction
            string cffPath = "samples/Montserrat-Regular.cff";
            if (!File.Exists(cffPath))
            {
                Console.Error.WriteLine($"File not found: {cffPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Create FontDefinition for the CFF font
            var cffDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(cffPath));
            Font font = Font.Open(cffDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open the CFF font.");
                Environment.ExitCode = 1;
                return;
            }

            // Retrieve all glyph IDs
            GlyphId[] glyphIds = font.GetAllGlyphIds() ?? Array.Empty<GlyphId>();

            // Write glyph IDs to the report file
            using (var writer = new StreamWriter(outputPath))
            {
                writer.WriteLine($"Font: {font.FontName}");
                writer.WriteLine($"Glyph count: {glyphIds.Length}");
                writer.WriteLine("Glyph IDs:");
                foreach (var gid in glyphIds)
                {
                    writer.WriteLine(gid.ToString());
                }
            }

            // Summary output
            Console.WriteLine($"{font.FontName} ({glyphIds.Length} glyphs) – report written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
