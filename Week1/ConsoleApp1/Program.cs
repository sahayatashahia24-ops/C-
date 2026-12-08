namespace PersonalDetails
{
    public class MotivationalQuote
    {
        // TODO 1: declare a field to hold the quote.
        private readonly string _quote;

        // TODO 2: write a constructor.
        public MotivationalQuote(string quote)
        {
            _quote = quote;
        }

        public void PrintQuote()
        {
            // TODO 3: print the heading and the stored quote.
            Console.WriteLine("========== Quote of the Day ==========");
            Console.WriteLine($"\"{ _quote}\"");
        }
    }
}