using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Ttf;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string inputPath = "samples/Montserrat-Regular.woff";
            string outputPath = "output/glyph_A.txt";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the font using a FontDefinition with correct extension
            var fontDef = new FontDefinition(
                FontType.TTF,
                new FontFileDefinition("woff", new FileSystemStreamSource(inputPath))
            );

            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Cast to TtfFont to access GetGlyphById(string)
            if (font is not TtfFont ttfFont)
            {
                Console.Error.WriteLine("Loaded font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            // Retrieve glyph by name (e.g., "A")
            string glyphName = "A";
            Glyph glyph = ttfFont.GetGlyphById(glyphName);
            if (glyph == null)
            {
                Console.Error.WriteLine($"Glyph \"{glyphName}\" not found in the font.");
                Environment.ExitCode = 1;
                return;
            }

            // Write glyph outline points to the output file
            using (var writer = new StreamWriter(outputPath))
            {
                writer.WriteLine($"Font: {font.FontName}");
                writer.WriteLine($"Glyph Name: {glyphName}");
                writer.WriteLine($"Number of Segments: {glyph.Path?.Segments?.Count ?? 0}");
                writer.WriteLine("Segments:");

                var segments = glyph.Path?.Segments;
                if (segments != null)
                {
                    foreach (var segment in segments)
                    {
                        writer.WriteLine(segment?.ToString() ?? "null");
                    }
                }
            }

            // Summary output
            Console.WriteLine($"Processed glyph \"{glyphName}\" from font \"{font.FontName}\".");
            Console.WriteLine($"Segments written to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
