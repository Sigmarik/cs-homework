namespace Calculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Write an expression to evaluate, the program will do its best to compute the result.");
            Console.WriteLine("Type 'exit' to quit.\n");

            while (true)
            {
                Console.Write("> ");
                var input = Console.ReadLine()?.Trim();

                if (input == null) break;

                if (string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }

                try
                {
                    var tokens = Tokenizer.Tokenize(input);
                    var result = Interpreter.Interpret(tokens);
                    Console.WriteLine($"Result: {result}\n");
                }
                catch (ParsingError ex)
                {
                    Console.WriteLine($"{ex.Message}\n");
                }
            }
        }
    }
}
