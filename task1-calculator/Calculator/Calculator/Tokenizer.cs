using System.Globalization;

namespace Calculator
{
    public class Tokenizer
    {
        public static List<GenericToken> Tokenize(string input)
        {
            var tokens = new List<GenericToken>();
            var charIdx = 0;

            while (charIdx < input.Length)
            {
                if (char.IsWhiteSpace(input[charIdx]))
                {
                    charIdx++;
                    continue;
                }

                char current = input[charIdx];

                if (char.IsDigit(current) || current == '.')
                {
                    var start = charIdx;
                    while (charIdx < input.Length && (char.IsDigit(input[charIdx]) || input[charIdx] == '.'))
                    {
                        charIdx++;
                    }
                    var numberStr = input.Substring(start, charIdx - start);
                    try
                    {
                        var value = double.Parse(numberStr, CultureInfo.InvariantCulture);
                        tokens.Add(new NumberToken(value));
                    }
                    catch (FormatException)
                    {
                        throw new ArgumentException($"Invalid number format: '{numberStr}'");
                    }
                    continue;
                }

                // Single-character tokens
                switch (current)
                {
                    case '+':
                        tokens.Add(new AdditionToken());
                        break;
                    case '-':
                        tokens.Add(new SubtractionToken());
                        break;
                    case '*':
                        tokens.Add(new MultiplicationToken());
                        break;
                    case '/':
                        tokens.Add(new DivisionToken());
                        break;
                    case '(':
                        tokens.Add(new BracketOpenToken());
                        break;
                    case ')':
                        tokens.Add(new BracketCloseToken());
                        break;
                    default:
                        throw new ParsingError($"Invalid character in expression: '{current}'");
                }

                charIdx++;
            }

            return tokens;
        }
    }
}
