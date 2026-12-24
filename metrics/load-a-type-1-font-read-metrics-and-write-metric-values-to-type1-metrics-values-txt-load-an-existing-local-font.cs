using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;

class Program
{
    static void Main()
    {
        try
        {
            // Paths
            string type1InputPath = "samples/Montserrat-Regular.cff";
            string type1OutputPath = "output/type1_metrics_values.txt";
            string otherInputPath = "samples/SourceCodePro-Regular.otf";
            string glyphOutputPath = "output/glyph_ids.txt";

            // Validate input files
            if (!File.Exists(type1InputPath))
            {
                Console.Error.WriteLine($"File not found: {type1InputPath}");
                Environment.ExitCode = 1;
                return;
            }
            if (!File.Exists(otherInputPath))
            {
                Console.Error.WriteLine($"File not found: {otherInputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directories exist
            Directory.CreateDirectory(Path.GetDirectoryName(type1OutputPath) ?? ".");
            Directory.CreateDirectory(Path.GetDirectoryName(glyphOutputPath) ?? ".");

            // Load Type-1 (CFF) font and write metrics
            var type1Def = new FontDefinition(
                FontType.CFF,
                new FontFileDefinition("cff", new FileSystemStreamSource(type1InputPath))
            );
            Font type1Font = Font.Open(type1Def);
            if (type1Font == null)
            {
                Console.Error.WriteLine("Failed to open Type-1 font.");
                Environment.ExitCode = 1;
                return;
            }

            var metrics = type1Font.Metrics;
            using (var writer = new StreamWriter(type1OutputPath))
            {
                writer.WriteLine($"FontName: {type1Font.FontName}");
                writer.WriteLine($"UnitsPerEM: {metrics.UnitsPerEM}");
                writer.WriteLine($"TypoAscender: {metrics.TypoAscender}");
                writer.WriteLine($"TypoDescender: {metrics.TypoDescender}");
            }

            // Load another font and process glyphs for sample text
            var otherDef = new FontDefinition(
                FontType.OTF,
                new FontFileDefinition("otf", new FileSystemStreamSource(otherInputPath))
            );
            Font otherFont = Font.Open(otherDef);
            if (otherFont == null)
            {
                Console.Error.WriteLine("Failed to open secondary font.");
                Environment.ExitCode = 1;
                return;
            }

            string sampleText = "Hello, World!";
            GlyphId[] glyphIds = otherFont.GetGlyphsForText(sampleText);
            if (glyphIds == null || glyphIds.Length == 0)
            {
                Console.Error.WriteLine("No glyphs found for the sample text.");
                Environment.ExitCode = 1;
                return;
            }

            using (var writer = new StreamWriter(glyphOutputPath))
            {
                writer.WriteLine($"Text: {sampleText}");
                writer.WriteLine("GlyphIds (numeric):");
                foreach (var gid in glyphIds)
                {
                    if (gid == null)
                    {
                        writer.WriteLine("null");
                        continue;
                    }
                    // Convert GlyphId to its numeric representation
                    var numericId = gid.ToGlyphUInt32Id().Value;
                    writer.WriteLine(numericId);
                }
            }

            // Summary
            Console.WriteLine($"Metrics written to {type1OutputPath}");
            Console.WriteLine($"Glyph IDs written to {glyphOutputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
