namespace Calculator;

public abstract class GenericToken
{
    // Naught
}

public class NumberToken(double value) : GenericToken
{
    public double Value { get; } = value;
}

public class AdditionToken : GenericToken { }
public class SubtractionToken : GenericToken { }
public class MultiplicationToken : GenericToken { }
public class DivisionToken : GenericToken { }

public class BracketOpenToken : GenericToken { }
public class BracketCloseToken : GenericToken { }
