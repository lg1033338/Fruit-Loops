// Create a List of strings and add at least 5 fruits
        List<string> fruits = new List<string>()
        {
            "Apple", "Banana", "Cherry", "Mango", "Orange"
        };
        // Display the original list using a foreach loop
        Console.WriteLine("Original fruit list:");
        foreach (string fruit in fruits)
        {
            Console.WriteLine(fruit);
        }

        // Add at least 2 more fruits using .Add()
        fruits.Add("Pineapple");
        fruits.Add("Grapes");
        Console.WriteLine("\nAfter adding Pineapple and Grapes:");
        foreach (string fruit in fruits)
        {
            Console.WriteLine(fruit);
        }

        // Remove one fruit using .Remove()
        fruits.Remove("Banana");
        Console.WriteLine("After removing Banana:");
        foreach (string fruit in fruits)
        {
            Console.WriteLine(fruit);
        }

        // Use .Contains() to check if a fruit exists in the list
        Console.WriteLine("\nDoes the list contain 'Apple'? " + fruits.Contains("Apple"));

        // Use .IndexOf() to find the position of a fruit
        Console.WriteLine("The index of 'Mango' is: " + fruits.IndexOf("Mango"));

        // Use .Sort() to alphabetically order the list
        fruits.Sort();
        Console.WriteLine("\nAfter sorting alphabetically:");
        foreach (string fruit in fruits)
        {
            Console.WriteLine(fruit);
        }

        // Use .Reverse() to reverse the list
        fruits.Reverse();
        Console.WriteLine("\nAfter reversing the list:");
        foreach (string fruit in fruits)
        {
            Console.WriteLine(fruit);
        }

        // Display how many fruits are in the list using .Count
        Console.WriteLine("\nThere are " + fruits.Count + " fruits in the list.");

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();