namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = 5;
            int count = 0;

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    count++;
                    Console.WriteLine($"({i}, {j})");
                    Console.WriteLine("Obshto integracij: " + count); //n*n
                }
            }
        }           
    }
}
