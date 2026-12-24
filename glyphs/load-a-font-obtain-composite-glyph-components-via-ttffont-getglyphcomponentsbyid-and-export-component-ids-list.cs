using System;
using System.IO;
using System.Text;
using System.Linq;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        const string inputPath = "samples/Montserrat-Regular.ttf";
        const string outputPath = "output/components.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        try
        {
            // Open the font as TrueType
            Font baseFont = Font.Open(FontType.TTF, inputPath);
            if (baseFont == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Cast to TtfFont to access TrueType‑specific members
            TtfFont ttfFont = baseFont as TtfFont;
            if (ttfFont == null)
            {
                Console.Error.WriteLine($"Font is not a TrueType font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Retrieve all glyph identifiers
            GlyphId[] allGlyphIds = ttfFont.GetAllGlyphIds() ?? Array.Empty<GlyphId>();

            var sb = new StringBuilder();
            int compositeCount = 0;

            foreach (GlyphId gid in allGlyphIds)
            {
                // Create an empty GlyphIdList via reflection (no public ctor)
                var components = (GlyphIdList)Activator.CreateInstance(typeof(GlyphIdList), true);

                ttfFont.GetGlyphComponentsById(gid, components);

                if (components != null && components.Count > 0)
                {
                    compositeCount++;

                    // Convert the parent glyph id to its numeric value
                    uint parentId = gid.ToGlyphUInt32Id().Value;

                    // Convert component ids to numeric values
                    var componentIds = components
                        .Select(c => c.ToGlyphUInt32Id().Value)
                        .ToArray();

                    sb.AppendLine($"{parentId}: {string.Join(", ", componentIds)}");
                }
            }

            // Ensure the output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Write the result
            File.WriteAllText(outputPath, sb.ToString());

            // Summary
            Console.WriteLine($"Processed {ttfFont.NumGlyphs} glyphs, found {compositeCount} composite glyphs. Output written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
