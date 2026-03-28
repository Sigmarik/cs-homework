namespace Inheritance;

public class ConcreteCar : ACar, IGas, IManual
{
    protected override string GetName()
    {
        return "A car made of concrete";
    }

    protected override string GetDetails()
    {
        return "this rune-etched monolith of rock and stone burns about 10 gallons per mile, " +
               "not a single piece of leaflover-approved tech is incorporated into its design!";
    }

    public void Refuel()
    {
        Console.WriteLine("[engine forge roars louder than a battalion of tanks, it is sure " +
                          "to disrupt every local knife-ears' meditation]");
    }

    public void MoneyShift()
    {
        Console.WriteLine("Hit it with a pickaxe 'til it purrs like a kitt'n!");
    }
}