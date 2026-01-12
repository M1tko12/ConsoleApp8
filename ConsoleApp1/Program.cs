namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int x;

            do
            {
                Console.Write("Vuvedi Chislo mejdu 1 do 10: ");
                x = int.Parse(Console.ReadLine() ?? "0");
            }
            while (x < 1 || x > 10);

            Console.WriteLine("OK! x = " + x);
        }
    }
}
