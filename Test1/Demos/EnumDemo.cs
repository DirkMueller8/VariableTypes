namespace TestSpace.Demos
{
    static class EnumDemo
    {
        // Topics to practise:
        // - declaring an enum and its underlying values
        // - converting to and from string / int
        // - [Flags] enums and bitwise combination
        // - switch expressions over enums

        public static void Run()
        {
            string whichTimeOfTheDay = "Morning";
            int which = default;

            Console.WriteLine("An enum is a user-defined special value type, hence a compile-time constant.");
            Console.WriteLine("It let's me specify a group of named numeric constants");
            Console.WriteLine("An enum is immutable during runtime.");
            Console.WriteLine("The code around an enum is checked by the compiler, which makes it safe to use.");

            Console.WriteLine("Extracting the afternoon of a day is " + (int)TimeOfDay.Afternoon);
            Console.WriteLine("Extracting the second color is " + (long)Color.Green);
            Console.WriteLine("A pitfall is when I access some member that does not exist");
            Console.WriteLine("The pitfall that actually happens at runtime is casting an integer that matches no member. The compiler accepts it, and nothing is thrown");
            
            TimeOfDay t = (TimeOfDay)7;
            Console.WriteLine(t);                 // prints "7", no exception

            Console.WriteLine("If I use the Enum.IsDefined function for 7 it gives a False:");
            Console.WriteLine(Enum.IsDefined(t)); // prints "False"

            Console.WriteLine("If I try to parse a non-existent enum member it gives an exception:");

            try
            {
                Enum.Parse<TimeOfDay>("Night");       // throws ArgumentException
            }
            catch (System.ArgumentException ex)
            {
                Console.WriteLine($"Exception type: {ex.GetType().Name}");
                Console.WriteLine($"Message: {ex.Message}");
            }

            // Successful parsing of an enum:
            Console.WriteLine("Success: " + Enum.Parse<TimeOfDay>("Evening"));

            // Switch statement:
            switch (whichTimeOfTheDay)
            {
                case "Morning":
                    which = 100;
                    break;
                case "Afternoon":
                    which = 101;
                    break;
                case "Evening":
                    which = 103;
                    break;
                default:
                    Console.WriteLine("Outside of range");
                    break;
            }
            Console.WriteLine($"The following value we get from the switch case: {which}");

            // Switch expression over an enum: each arm is a member of TimeOfDay.
            // The _ arm is the fallback for any value not listed.
            TimeOfDay timeOfDay = TimeOfDay.Morning;
            System.Console.WriteLine("Time of the day before Switch: " + timeOfDay);
            
            // Switch expression:
            string greeting = timeOfDay switch
            {
                TimeOfDay.Morning => "Good morning",
                TimeOfDay.Afternoon => "Good afternoon",
                TimeOfDay.Evening => "Good evening",
                _ => "Unknown time of day"
            };
            Console.WriteLine("Switch expression result: " + greeting);

            // Read at runtime: list all names and values.
            Console.WriteLine("All names: " + string.Join(", ", Enum.GetNames<TimeOfDay>()));
            foreach (TimeOfDay value in Enum.GetValues<TimeOfDay>())
            {
                Console.WriteLine($"{value} = {(int)value}");
            }

            Permission1 v = Permission1.None;
            Permission1 p1 = Permission1.Read | Permission1.Write; // Bitwise OR: 001 and 010 -> 3

            // [Flags]: values are powers of two, so they combine with | and can be removed with &= ~.
            Permission2 p2 = Permission2.Read | Permission2.Write;
            Console.WriteLine($"None: {v}");                        // Read, Write
            Console.WriteLine($"p1? {p1}");
            Console.WriteLine($"Combined Read & Write: {p2}");                        // Read, Write
            Console.WriteLine($"Has Write? {p2.HasFlag(Permission2.Write)}");


            p2 &= ~Permission2.Write;                                     // remove Write
            Console.WriteLine($"After removing Write: {p2}");            // Read
        }

        // Declaring an enum can be done as follows
        // The access modifier comes first followed by the type and name
        public enum TimeOfDay  // if not specified it is of type integer
        { 
            Morning = 0, 
            Afternoon = 1, 
            Evening = 2 
        }

        private enum Permission1
        {
            None = 0,
            Read = 1,
            Write = 2,
            Execute = 4
        }

        [Flags]
        private enum Permission2
        {
            None = 0,
            Read = 1,
            Write = 2,
            Execute = 4
        }

        private enum Color : long // here it is of type long
        {
            Red = 10,
            Green = 11,
            Blue = 12
        } 
    }
}
