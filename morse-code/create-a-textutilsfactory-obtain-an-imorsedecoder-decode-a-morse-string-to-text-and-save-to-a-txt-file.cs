using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded Morse string
            string morse = "... --- ...";

            // Output file path
            string outputPath = "output/morse.txt";

            // Ensure the output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Decode Morse using custom decoder
            var decoder = new MyMorseDecoder();
            string decoded = decoder.Decode(morse);

            // Write the decoded text to the output file
            File.WriteAllText(outputPath, decoded);

            // Print a short summary
            Console.WriteLine($"Morse \"{morse}\" decoded to \"{decoded}\". Saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}

class MyMorseDecoder
{
    private static readonly System.Collections.Generic.Dictionary<string, string> _morseMap = new()
    {
        // Letters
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
        // Digits
        {"-----", "0"},
        {".----", "1"},
        {"..---", "2"},
        {"...--", "3"},
        {"....-", "4"},
        {".....", "5"},
        {"-....", "6"},
        {"--...", "7"},
        {"---..", "8"},
        {"----.", "9"},
        // Punctuation (optional)
        {".-.-.-", "."},
        {"--..--", ","},
        {"..--..", "?"},
        {".----.", "'"},
        {"-.-.--", "!"},
        {"-..-.", "/"},
        {"-.--.", "("},
        {"-.--.-", ")"},
        {".-...", "&"},
        {"---...", ":"},
        {"-.-.-.", ";"},
        {"-...-", "="},
        {".-.-.", "+"},
        {"-....-", "-"},
        {"..--.-", "_"},
        {".-..-.", "\""},
        {".--.-.", "@"}
    };

    public string Decode(string morse)
    {
        if (string.IsNullOrWhiteSpace(morse))
            return string.Empty;

        // Split words: treat three spaces or double spaces as word separators
        var wordSeparators = new[] { "   ", "  " };
        var words = morse.Trim().Split(wordSeparators, StringSplitOptions.RemoveEmptyEntries);
        var decodedWords = new System.Collections.Generic.List<string>();

        foreach (var word in words)
        {
            var letters = word.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            var decodedWord = "";
            foreach (var letter in letters)
            {
                if (_morseMap.TryGetValue(letter, out var ch))
                    decodedWord += ch;
                else
                    decodedWord += "?";
            }
            decodedWords.Add(decodedWord);
        }

        return string.Join(" ", decodedWords);
    }
}
