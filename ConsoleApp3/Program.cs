namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = 6;
            int count = 0; 

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++) 
                {
                count++;
                    Console.WirteLine("Integacij: " + count); // ~ n*(n+1)/2
                }

            }
        }
    }
}
