using System;
using System.IO;
using System.Collections.Generic;
using System.Text;

class Program
{
    static void Main()
    {
        try
        {
            // Morse sequence to decode (dots, dashes, and '/' as word separator)
            string morseSequence = "... --- ... / .- -...";

            // Decode the Morse sequence to plain text
            string decodedText = DecodeMorse(morseSequence);

            // Prepare output path
            string outputPath = "output/decoded.md";

            // Ensure the output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

            // Write the decoded text to a markdown file
            string markdownContent = $"# Decoded Morse\n\n{decodedText}\n";
            File.WriteAllText(outputPath, markdownContent);

            // Summary output
            Console.WriteLine($"Decoded text: {decodedText}");
            Console.WriteLine($"Markdown file saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }

    static string DecodeMorse(string sequence)
    {
        var morseMap = new Dictionary<string, string>
        {
            {".-", "A"},
            {"-...", "B"},
            {"-.-.", "C"},
            {"-..", "D"},
            {".", "E"},
            {"..-.", "F"},
            {"--.", "G"},
            {"....", "H"},
            {"..", "I"},
            {".---", "J"},
            {"-.-", "K"},
            {".-..", "L"},
            {"--", "M"},
            {"-.", "N"},
            {"---", "O"},
            {".--.", "P"},
            {"--.-", "Q"},
            {".-.", "R"},
            {"...", "S"},
            {"-", "T"},
            {"..-", "U"},
            {"...-", "V"},
            {".--", "W"},
            {"-..-", "X"},
            {"-.--", "Y"},
            {"--..", "Z"},
            {"-----", "0"},
            {".----", "1"},
            {"..---", "2"},
            {"...--", "3"},
            {"....-", "4"},
            {".....", "5"},
            {"-....", "6"},
            {"--...", "7"},
            {"---..", "8"},
            {"----.", "9"}
        };

        var words = sequence.Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries);
        var decodedWords = new List<string>();

        foreach (var word in words)
        {
            var letters = word.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            var sb = new StringBuilder();

            foreach (var letter in letters)
            {
                if (morseMap.TryGetValue(letter, out var decodedChar))
                    sb.Append(decodedChar);
                else
                    sb.Append('?');
            }

            decodedWords.Add(sb.ToString());
        }

        return string.Join(' ', decodedWords);
    }
}
