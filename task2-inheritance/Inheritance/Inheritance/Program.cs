namespace Inheritance;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Car type glossary or something, pick the car of your choosing!");
        Console.WriteLine("Type 'exit' to quit (disabled if this program is your eternal punishment).");

        Console.WriteLine("\nAvailable car types:");
        foreach (CarType carType in Enum.GetValues(typeof(CarType)))
        {
            Console.WriteLine(" - " + carType);
        }
        
        while (true)
        {
            Console.Write("> ");
            var input = Console.ReadLine()?.Trim();

            if (input == null) break;
            if (string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase)) break;
            
            if (Enum.TryParse<CarType>(input, true, out CarType carType))
            {
                ICar car = CarFactory.CreateCar(carType);
                Console.WriteLine("Here is your car: " +car.GetDescription());
            }
            else
            {
                Console.WriteLine("That car does not exist.");
            }
        }
    }
}