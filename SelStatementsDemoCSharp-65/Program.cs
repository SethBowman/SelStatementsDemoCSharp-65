namespace SelStatementsDemoCSharp_65;

class Program
{
    static void Main(string[] args)
    {
        //if else statement

        int x = 8;
        int y = 71;
        
        if (x == y)
        {
            Console.WriteLine("Numbers are equal.");
        }
        else if (x > y)
        {
            Console.WriteLine($"{x} is greater than {y}.");
        }
        else
        {
            Console.WriteLine($"{x} is less than {y}.");
        } 

        Console.WriteLine("Continue on..");
        
        //ternary operator (inline if statement)

        int age = 17;
        
        string ageCheck = age > 18 ? "Adult" : "Child";
        Console.WriteLine(ageCheck);
        
        //switch case

        string today = "HEY";

        switch (today.ToLower())
        {
            case "monday":
            case "mon":
                Console.WriteLine("Today is Monday.");
                break;
            case "tuesday":
                Console.WriteLine("Today is Tuesday.");
                break;
            case "wednesday":
                Console.WriteLine("Today is Wednesday.");
                break;
            case "thursday":
                Console.WriteLine("Today is Thursday.");
                break;
            case "friday":
                Console.WriteLine("Today is Friday.");
                break;
            case "saturday":
                Console.WriteLine("Today is Saturday.");
                break;
            case "sunday":
                Console.WriteLine("Today is Sunday.");
                break;
            default:
                Console.WriteLine("That is not a valid day of the week.");
                break;
        }
    }
}
