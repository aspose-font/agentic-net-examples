using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Renderers;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "samples/Montserrat-Regular.cff";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            var fd = new FontDefinition(FontType.CFF, new FontFileDefinition("cff", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fd);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            string text = "Lorem ipsum dolor sit amet, consectetur adipiscing elit. Sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat.";
            double fontSize = 48; // points

            // Simple word‑by‑word wrapping: break into lines of up to 40 characters.
            int maxLineLength = 40;
            var words = text.Split(' ');
            var wrapped = new System.Text.StringBuilder();
            var line = new System.Text.StringBuilder();

            foreach (var word in words)
            {
                if (line.Length + word.Length + 1 > maxLineLength)
                {
                    wrapped.AppendLine(line.ToString().TrimEnd());
                    line.Clear();
                }
                line.Append(word).Append(' ');
            }
            if (line.Length > 0)
                wrapped.AppendLine(line.ToString().TrimEnd());

            string wrappedText = wrapped.ToString();

            using Stream imageStream = RenderingUtils.DrawText(font, wrappedText, fontSize);

            string outputPath = "output/rendered.png";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? string.Empty);

            using (FileStream fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                imageStream.CopyTo(fileStream);
            }

            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) rendered to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
