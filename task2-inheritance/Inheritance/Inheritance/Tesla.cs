namespace Inheritance;

public class Tesla : ACar, IElectric, IAutomatic
{
    protected override string GetName()
    {
        return "Tesla";
    }

    protected override string GetDetails()
    {
        return "an electric car with automatic transmission that can drive itself back " +
               "to the dealership the moment the subscription expires.";
    }

    public void Recharge()
    {
        Console.WriteLine("I will drive back to the dealership if you ever charge me without praying to Musk again.");
    }
}