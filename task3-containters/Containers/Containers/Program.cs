namespace Containers;

// DISCLAIMER: I HAVE used an LLM to write this demonstratory code
//             as I am too lazy to come up with creative usage examples myself.
//             Besides, I kind of like the format it decided to present the
//             program outputs in, I think it is kind of nice even though the
//             code itself is a mess.
class Program
{
    static void Main()
    {
        DemonstrateTask1();
        DemonstrateTask2();
    }

    static void DemonstrateTask1()
    {
        Console.WriteLine("=== Task 1: Repository Demonstration ===");
        Repository<Product> productRepo = new Repository<Product>();
        Repository<User> userRepo = new Repository<User>();

        Product laptop = new Product(1, "Laptop", 1500.00m);
        Product mouse = new Product(2, "Mouse", 50.00m);
        Product monitor = new Product(3, "Monitor", 1200.00m);

        productRepo.Add(laptop);
        productRepo.Add(mouse);
        productRepo.Add(monitor);
        Console.WriteLine($"Products count: {productRepo.Count}");

        User userOne = new User(1, "alice");
        User userTwo = new User(2, "bob");
        userRepo.Add(userOne);
        userRepo.Add(userTwo);
        Console.WriteLine($"Users count: {userRepo.Count}");

        Console.WriteLine("\nGet product by Id 2:");
        Product? foundProduct = productRepo.GetById(2);
        if (foundProduct != null)
            Console.WriteLine($"  Found: {foundProduct.Name} - {foundProduct.Price:C}");

        Console.WriteLine("\nFind products with price > 1000:");
        IReadOnlyList<Product> expensiveProducts = productRepo.Find(product => product.Price > 1000);
        foreach (Product product in expensiveProducts)
        {
            Console.WriteLine($"  {product.Name} - {product.Price:C}");
        }

        Console.WriteLine("\nAttempt to add duplicate product (Id=1):");
        try
        {
            productRepo.Add(new Product(1, "Duplicate Laptop", 900.00m));
        }
        catch (InvalidOperationException exception)
        {
            Console.WriteLine($"  Exception caught: {exception.Message}");
        }

        Console.WriteLine("\nRemove user with Id=3 (non-existing):");
        bool removed = userRepo.Remove(3);
        Console.WriteLine($"  Removal result: {removed}");

        Console.WriteLine("Remove user with Id=1:");
        removed = userRepo.Remove(1);
        Console.WriteLine($"  Removal result: {removed}, Users count: {userRepo.Count}");
    }

    static void DemonstrateTask2()
    {
        Console.WriteLine("\n=== Task 2: CollectionUtils Demonstration ===");

        List<int> intList = new List<int> { 1, 2, 2, 3, 3, 3, 4, 1 };
        List<int> distinctInts = CollectionUtils.Distinct(intList);
        Console.WriteLine("Distinct integers: " + string.Join(", ", distinctInts));

        List<string> stringList = new List<string> { "apple", "banana", "apple", "cherry", "banana" };
        List<string> distinctStrings = CollectionUtils.Distinct(stringList);
        Console.WriteLine("Distinct strings: " + string.Join(", ", distinctStrings));

        List<string> words = new List<string> { "one", "two", "three", "four", "five", "six", "seven", "eight" };
        var groupedByLength = CollectionUtils.GroupBy(words, word => word.Length);
        Console.WriteLine("\nGrouped words by length:");
        foreach (var group in groupedByLength)
        {
            Console.WriteLine($"  Length {group.Key}: [{string.Join(", ", group.Value)}]");
        }

        Dictionary<string, int> firstDict = new Dictionary<string, int>
        {
            ["apple"] = 3,
            ["banana"] = 2
        };
        Dictionary<string, int> secondDict = new Dictionary<string, int>
        {
            ["banana"] = 5,
            ["cherry"] = 4
        };
        var mergedDict = CollectionUtils.Merge(firstDict, secondDict, (firstValue, secondValue) => firstValue + secondValue);
        Console.WriteLine("\nMerged dictionaries (sum resolver):");
        foreach (var pair in mergedDict)
        {
            Console.WriteLine($"  {pair.Key}: {pair.Value}");
        }

        List<Product> productList = new List<Product>
        {
            new Product(1, "Book", 39.99m),
            new Product(2, "Pen", 5.49m),
            new Product(3, "Backpack", 89.99m)
        };
        Product mostExpensive = CollectionUtils.MaxBy(productList, product => product.Price);
        Console.WriteLine($"\nMost expensive product: {mostExpensive.Name} - {mostExpensive.Price:C}");
    }
}