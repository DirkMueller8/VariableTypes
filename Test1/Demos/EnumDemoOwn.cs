namespace TestSpace.Demos
{
    static class EnumDemoOwn
    {
        // Declaring an enum, [Flags] with powers of two, 
        // combining with |, testing with HasFlag, 
        // removing with &= ~, 
        // and a switch expression with a _ fallback

        public static void Run()
        {
            daysOfWeek valueEnum = daysOfWeek.Tuesday;
            System.Console.WriteLine("Value of Tuesday: " + (int)valueEnum);

            string day = valueEnum switch
            {
                daysOfWeek.Monday => "First day of week",
                daysOfWeek.Tuesday => "Second day of week",
                _ => "Rest of the week"
            };
            System.Console.WriteLine("Result from switch: " + day);

            daysOfWeekWithFlags dWeek = daysOfWeekWithFlags.Saturday | daysOfWeekWithFlags.Sunday;
            System.Console.WriteLine("Flag result: " + dWeek);

            dWeek &= ~daysOfWeekWithFlags.Sunday;
            System.Console.WriteLine("Flag result after reduction: " + dWeek);

        }
    
        [Flags]
        enum daysOfWeekWithFlags
            {
                Monday = 1,
                Tuesday = 2,
                Wednesday = 4,
                Thursday = 8,
                Friday = 16,
                Saturday = 32,
                Sunday = 64
            }
        enum daysOfWeek
        {
            Monday,
            Tuesday,
            Wednesday,
            Thursday,
            Friday,
            Saturday,
            Sunday
        }
    }
}
