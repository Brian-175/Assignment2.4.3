using System.Security.Cryptography.X509Certificates;

class Program
{
    static void Main(string[] args)
    {
        Quadrant.Finder();
    }
}

class Quadrant
{
    public static void Finder()
    {
        Console.WriteLine("Input value for X");
        int X = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Input value for Y");
        int Y = Convert.ToInt32(Console.ReadLine());

        if (X == 0 || Y == 0)
        {
            Console.WriteLine("The coordinate is not in a quadrant");
            return;
        }
        switch (true)
        {
            case true when X > 0 && Y > 0:
                Console.WriteLine($"The coordinate point ({X}, {Y}) lies in the first quadrant");
                break;
            case true when X < 0 && Y > 0:
                Console.WriteLine($"The coordinate point ({X}, {Y}) lies in the second quadrant");
                break;
            case true when X < 0 && Y < 0:
                Console.WriteLine($"The coordinate point ({X}, {Y}) lies in the third quadrant");
                break;
            case true when X > 0 && Y < 0:
                Console.WriteLine($"The coordinate point ({X}, {Y}) lies in the third quadrant");
                break;
        }
    }
}
        
