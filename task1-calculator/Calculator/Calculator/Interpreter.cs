namespace Calculator;

public class Interpreter
{
    public static double Interpret(List<GenericToken> tokens)
    {
        var index = 0;
        return ParseAddition(tokens, ref index);
    }

    private static double ParseAddition(List<GenericToken> tokens, ref int index)
    {
        var running = ParseMultiplication(tokens, ref index);
        while (index < tokens.Count)
        {
            if (tokens[index] is AdditionToken)
            {
                index++;
                running += ParseMultiplication(tokens, ref index);
            }
            else if (tokens[index] is SubtractionToken)
            {
                index++;
                running -= ParseMultiplication(tokens, ref index);
            }
            else
            {
                break;
            }
        }

        return running;
    }

    private static double ParseMultiplication(List<GenericToken> tokens, ref int index)
    {
        var running = ParsePrimary(tokens, ref index);
        while (index < tokens.Count)
        {
            if (tokens[index] is MultiplicationToken)
            {
                index++;
                running *= ParsePrimary(tokens, ref index);
            }
            else if (tokens[index] is DivisionToken)
            {
                index++;
                var divisor = ParsePrimary(tokens, ref index);
                if (divisor == 0)
                    throw new ParsingError("Division by zero");
                running /= divisor;
            }
            else
            {
                break;
            }
        }

        return running;
    }

    private static double ParsePrimary(List<GenericToken> tokens, ref int index)
    {
        if (index >= tokens.Count)
            throw new ParsingError("Unexpected end of input");

        switch (tokens[index])
        {
            case NumberToken numberToken:
                index++;
                return numberToken.Value;
            case BracketOpenToken:
            {
                index++;
                var value = ParseAddition(tokens, ref index);
                if (index >= tokens.Count || !(tokens[index] is BracketCloseToken))
                    throw new ParsingError("Expected closing bracket");
                index++;
                return value;
            }
            case SubtractionToken:
            {
                index++;
                return -ParsePrimary(tokens, ref index);
            }
            default:
                throw new ParsingError($"Unexpected token: {tokens[index].GetType().Name}");
        }
    }
}