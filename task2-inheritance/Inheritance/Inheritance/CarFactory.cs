namespace Inheritance;

public class CarFactory
{
    public static ICar CreateCar(CarType type)
    {
        return type switch
        {
            CarType.Concrete => new ConcreteCar(),
            CarType.Tesla => new Tesla(),
            CarType.Toyota => new Toyota(),
            CarType.Doretta => new Drilldozer(),
            CarType.Intro => new IntroCar(),
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
        };
    }
}