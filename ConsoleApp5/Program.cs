namespace ConsoleApp5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = 16;
            int count = 0;
            
            for (int i = 0; i < n; i++)
            {
                for (int j = 1;  j < n; j *= 2)
                {
                    count++;
                    Console.WriteLine("Integracij: " + count); // n * log2(n)
                }
            }
        }
    }
}
