
using System;
class Program
{
    static void Main()
    {
        Console.Write("Введите n: ");
        int n = int.Parse(Console.ReadLine());
        int h = 0;

        for (int i = 1; i <= n; i++)
        {
            int s = int.Parse(Console.ReadLine());

            if (s == 5)
                h++; ;
            
        }

        
            Console.WriteLine($"{h}");
        
    }
}