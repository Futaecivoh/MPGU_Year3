namespace Inheritance;

public class Program
{
    static void Main()
    {
        var jumper = new Jumper("Судока", 69, 5);
        var sprinter = new Sprinter("Аркадий", 420, 3);

        Console.WriteLine(jumper);
        Console.WriteLine(sprinter);

        jumper.ImprovePerformance();
        Console.WriteLine(jumper);
        
        sprinter.ImprovePerformance();
        Console.WriteLine(sprinter);
    }
}