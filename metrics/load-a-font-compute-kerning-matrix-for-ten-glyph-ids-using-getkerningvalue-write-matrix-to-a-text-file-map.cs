using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        const string inputPath = "samples/SourceCodePro-Regular.otf";
        const string outputPath = "output/kerning_matrix.txt";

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

            // Load the font
            var fileDef = new FontFileDefinition("otf", new FileSystemStreamSource(inputPath));
            var fontDef = new FontDefinition(FontType.OTF, fileDef);
            Font font = Font.Open(fontDef);

            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Characters to map to glyph IDs (10 characters)
            const string chars = "ABCDEFGHIJ";
            var glyphIds = new List<GlyphId>();

            foreach (char ch in chars)
            {
                GlyphId gid = font.Encoding.UnicodeToGid(ch);
                if (gid == null)
                {
                    Console.Error.WriteLine($"Missing glyph for character '{ch}'.");
                    Environment.ExitCode = 1;
                    return;
                }
                // Verify glyph exists
                Glyph glyph = font.GetGlyphById(gid);
                if (glyph == null)
                {
                    Console.Error.WriteLine($"Glyph not found for character '{ch}'.");
                    Environment.ExitCode = 1;
                    return;
                }
                glyphIds.Add(gid);
            }

            int n = glyphIds.Count;
            double[,] matrix = new double[n, n];

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    matrix[i, j] = font.Metrics.GetKerningValue(glyphIds[i], glyphIds[j]);
                }
            }

            // Write matrix to file
            using (var writer = new StreamWriter(outputPath))
            {
                writer.WriteLine($"Kerning matrix for font '{font.FontName}'");
                writer.WriteLine($"Characters: {chars}");
                writer.WriteLine();

                // Header row
                writer.Write("\t");
                foreach (char ch in chars)
                {
                    writer.Write($"{ch}\t");
                }
                writer.WriteLine();

                for (int i = 0; i < n; i++)
                {
                    writer.Write($"{chars[i]}\t");
                    for (int j = 0; j < n; j++)
                    {
                        writer.Write($"{matrix[i, j]}\t");
                    }
                    writer.WriteLine();
                }
            }

            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - kerning matrix written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
