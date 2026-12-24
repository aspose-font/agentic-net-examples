using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string inputPath = "samples/Montserrat-Regular.ttf";
            string outputPath = "output/components.csv";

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
            var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Cast to TtfFont
            TtfFont ttfFont = font as TtfFont;
            if (ttfFont == null)
            {
                Console.Error.WriteLine("Loaded font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            // Choose a glyph name to inspect (e.g., "A")
            string glyphName = "A";

            // Prepare a list to receive component IDs (using reflection to bypass non‑public ctor)
            GlyphIdList components = (GlyphIdList)Activator.CreateInstance(typeof(GlyphIdList), true);

            // Retrieve components (if any)
            ttfFont.GetGlyphComponentsById(glyphName, components);

            // Write component IDs to CSV
            using (var writer = new StreamWriter(outputPath))
            {
                foreach (var gid in components)
                {
                    writer.WriteLine(gid.ToString());
                }
            }

            // Summary output
            Console.WriteLine($"Font: {ttfFont.FontName} ({ttfFont.NumGlyphs} glyphs)");
            Console.WriteLine($"Glyph \"{glyphName}\" component count: {components.Count}");
            Console.WriteLine($"Components saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
