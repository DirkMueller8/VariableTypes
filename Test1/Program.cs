using TestSpace.Demos;

namespace TestSpace
{
    class Program
    {
        static void Main(string[] args)
        {
            // Add a new demo by adding one line here.
            var demos = new (string Title, Action Run)[]
            {
                ("Methods",                 MethodsDemo.Run),
                ("Expression-bodied members", ExpressionBodyDemo.Run),
                ("Arrays",                  ArrayDemo.Run),
                ("List<T>",                 ListDemo.Run),
                ("Dictionary<TKey,TValue>", DictionaryDemo.Run),
                ("HashSet<T>",              HashSetDemo.Run),
                ("Queue & Stack",           QueueStackDemo.Run),
                ("Tuples",                  TupleDemo.Run),
                ("Enums",                   EnumDemo.Run),
                ("Enums Own",               EnumDemoOwn.Run),
                ("Value types",             ValueTypesDemo.Run),
                ("Reference types",         ReferenceTypesDemo.Run),
                ("Value vs reference",      ValueVsReferenceDemo.Run),
                ("Records",                 RecordDemo.Run),
            };

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("=== C# Basics Practice ===");
                for (int i = 0; i < demos.Length; i++)
                {
                    Console.WriteLine($"{i + 1,2}. {demos[i].Title}");
                }
                Console.WriteLine(" 0. Exit");
                Console.Write("Select: ");

                string? input = Console.ReadLine();
                if (input is null)            // end of input stream
                    break;

                if (!int.TryParse(input, out int choice))
                {
                    Console.WriteLine("Please enter a number.");
                    continue;
                }

                if (choice == 0)
                    break;

                if (choice < 1 || choice > demos.Length)
                {
                    Console.WriteLine("That number is not on the menu.");
                    continue;
                }

                Console.WriteLine();
                try
                {
                    demos[choice - 1].Run();
                }
                catch (Exception ex)
                {
                    // A broken demo should not close the whole program.
                    Console.WriteLine($"Demo stopped with an exception: {ex.GetType().Name}: {ex.Message}");
                }

                Console.WriteLine();
                Console.WriteLine("Press Enter to return to the menu...");
                Console.ReadLine();
            }
        }
    }
}
