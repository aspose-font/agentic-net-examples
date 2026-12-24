using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Renderers;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;
using Aspose.Font.Ttf;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded input and output paths
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/rendered.png";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Open the font
            Font font = Font.Open(FontType.CFF, inputPath);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Prepare text with simple word‑wrapping (max width ~400 px)
            string sentence = "The quick brown fox jumps over the lazy dog.";
            int maxCharsPerLine = 20; // approximate
            string wrapped = "";
            int currentLen = 0;
            foreach (string word in sentence.Split(' '))
            {
                if (currentLen + word.Length + 1 > maxCharsPerLine)
                {
                    wrapped = wrapped.TrimEnd() + "\n";
                    currentLen = 0;
                }
                wrapped += word + " ";
                currentLen += word.Length + 1;
            }
            wrapped = wrapped.TrimEnd();

            // Render the text to a PNG stream
            double fontSize = 48; // points
            Stream imageStream = RenderingUtils.DrawText(font, wrapped, fontSize);
            if (imageStream == null)
            {
                Console.Error.WriteLine("Rendering failed.");
                Environment.ExitCode = 1;
                return;
            }

            // Save the PNG
            using (var outFile = File.Create(outputPath))
            {
                imageStream.CopyTo(outFile);
            }

            // Summary
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) rendered to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
