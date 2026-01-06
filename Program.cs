using System;
namespace B1Rashad
{
    class Program
    {
        static void Main(string[] args)
        {
            int N = int.Parse(Console.ReadLine());
            int[] M = new int[N];

            while (N > 100 || N < 1)
            {
                Console.WriteLine("Please enter a correct input:");
                N = int.Parse(Console.ReadLine());
            }

            for (int i = 0; i < N; i++)
            {
                M[i] = int.Parse(Console.ReadLine());
                while (!(M[i] >= 0 || M[i] <= 1000))
                {
                    Console.WriteLine("Please enter a correct input:");
                    M[i] = int.Parse(Console.ReadLine());
                }
            }

            int maxRainAmount = 0;
            int dayIndex = 1;

            for (int i = 0; i < N; i++)
            {
                if (M[i] > maxRainAmount)
                {
                    maxRainAmount = M[i];
                    dayIndex = i + 1;
                }
            }

            Console.WriteLine(dayIndex);
        }
    }
}