namespace Inheritance;

public abstract class ACar : ICar
{
    public string GetDescription()
    {
        return GetName() + ", " + GetDetails();
    }
    
    protected abstract string GetName();
    protected abstract string GetDetails();
}