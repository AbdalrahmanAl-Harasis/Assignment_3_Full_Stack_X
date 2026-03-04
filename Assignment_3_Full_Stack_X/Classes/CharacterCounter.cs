namespace ConsoleApp1.Classes
{
    internal class WordAnalyzer
    {
        public string Text { get; set; } = string.Empty;

        public Dictionary<char, int> CharCount { get; set; } = new Dictionary<char, int>();

        public WordAnalyzer() { }

        public WordAnalyzer(string text)
        {
            Text = text;
        }

        public void Analyze()
        {
            if (string.IsNullOrEmpty(Text))
            {
                Console.WriteLine("Nothing to analyze.");
                return;
            }

            CharCount.Clear();

            foreach (char letter in Text)
            {
                if (CharCount.ContainsKey(letter))
                    CharCount[letter]++;
                else
                    CharCount[letter] = 1;
            }
        }

        public void DisplayResults()
        {
            if (CharCount.Count == 0) return;

            Console.WriteLine($"\nAnalysis for: \"{Text}\"");
            foreach (var letter in CharCount)
            {
                Console.WriteLine($"Letter: '{letter.Key}', Count: {letter.Value} Times");
            }
        }
    }
}