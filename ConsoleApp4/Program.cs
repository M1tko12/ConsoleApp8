namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = 100;
            int steps = 0;

            for (int i = 1; i < n; i *= 2) 
            {
                steps++;
                Console.WriteLine("i = " + i);
                Console.WriteLine("Broi stupki: " + steps); // ~ log2(n)
            }
        }
    }
}
