using ConsoleApp1.Classes;

Console.WriteLine("Enter a Word to count its letters:");
string input = Console.ReadLine() ?? string.Empty;
WordAnalyzer analyzer1 = new WordAnalyzer(input);
analyzer1.Analyze();
analyzer1.DisplayResults();