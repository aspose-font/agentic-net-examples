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
            // Hard‑coded input paths
            string inputCff = "samples/Montserrat-Regular.cff";
            string inputOtf = "samples/SourceCodePro-Regular.otf";

            // Output text file
            string outputPath = "output/glyph_status.txt";

            // Verify inputs
            if (!File.Exists(inputCff))
            {
                Console.Error.WriteLine($"File not found: {inputCff}");
                Environment.ExitCode = 1;
                return;
            }
            if (!File.Exists(inputOtf))
            {
                Console.Error.WriteLine($"File not found: {inputOtf}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

            using var writer = new StreamWriter(outputPath, false);

            void ProcessFont(string path, FontType type, string extension)
            {
                var fd = new FontDefinition(type, extension, new FileSystemStreamSource(path));
                Font font = Font.Open(fd);
                if (font == null)
                {
                    writer.WriteLine($"Failed to open font: {path}");
                    Console.Error.WriteLine($"Failed to open font: {path}");
                    return;
                }

                string status;
                if (font.Encoding == null)
                {
                    status = "Encoding missing";
                }
                else
                {
                    GlyphId glyphId = font.Encoding.UnicodeToGid('A');
                    Glyph glyph = null;
                    if (glyphId != null)
                    {
                        try
                        {
                            glyph = font.GetGlyphById(glyphId);
                        }
                        catch
                        {
                            // ignore exceptions when retrieving glyph
                        }
                    }

                    if (glyph == null)
                    {
                        status = "Glyph missing";
                    }
                    else if (glyph.State == GlyphState.ParsedWithErrors)
                    {
                        status = "ParsedWithErrors";
                    }
                    else
                    {
                        status = "OK";
                    }
                }

                writer.WriteLine($"Font: {font.FontName}, Glyph 'A' status: {status}");
                Console.WriteLine($"Processed {font.FontName}: Glyph 'A' status = {status}");
            }

            ProcessFont(inputCff, FontType.CFF, "cff");
            ProcessFont(inputOtf, FontType.OTF, "otf");

            writer.Flush();
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
