using WordCharLetterCountersOOPFun;

internal class Program
{
    private static void Main(string[] args)
    {
        //User enters a quote
        //How many words
        //How many characters
        //How many of each letter was used

        WordTools wt = new WordTools(); //Declaration and Instatiation

        string quote = "";

        Console.WriteLine("Please enter a quote to analyze:");
        quote = Console.ReadLine();

        Console.WriteLine($"Number of Words: {wt.WordCounter(quote)}"); //Using interpolation "$"
        Console.WriteLine("Number of Characters: " + wt.CharacterCounter(quote)); //Using concatenation

        Console.WriteLine("Alphabet Counts:"); wt.AlphabetCounter(quote);

    }
}