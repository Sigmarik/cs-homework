namespace Inheritance;

public class Drilldozer : ACar, IThorium, IAutomatic
{
    protected override string GetName()
    {
        return "DA DRILLDOZAH";
    }

    protected override string GetDetails()
    {
        return
            "describing this beast of metal and rage as a car is heretical. " +
            "40 tons, thorium engines, AI-enhanced automatic transmission and zero " +
            "regard for what is in front of or under the tracks of the divine machine.";
    }

    public void SacrificeASoulOfAVirginToTheMachineSpirit()
    {
        Console.WriteLine("[Sacrificed elven soul satiates the machine, its engines awaken]");
    }
}