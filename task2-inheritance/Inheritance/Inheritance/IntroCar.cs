namespace Inheritance;

public class IntroCar : ACar, IGas, IAutomatic
{
    protected override string GetName()
    {
        return "Intro Car";
    }

    protected override string GetDetails()
    {
        return "its engine makes gas identify as maple syrup, gets stuck in old people's driveways.";
    }

    public void Refuel()
    {
        Console.WriteLine("[The car is now ready to take you to the mountains]");
    }
}