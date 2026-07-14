namespace ConsoleApp5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int priceSmall = 25;
            int priceLarge = 35;
            double taxRate = 0.06;

            Console.WriteLine("Estimate for carpet cleaning service");

            Console.Write("Number of small carpets: ");
            int small = Convert.ToInt32(Console.ReadLine());

            Console.Write("Number of large carpets: ");
            int large = Convert.ToInt32(Console.ReadLine());

            int cost = small * priceSmall + large * priceLarge;
            double tax = cost * taxRate;
            double total = cost + tax;

            Console.WriteLine("\nPrice per small room: $" + priceSmall);
            Console.WriteLine("Price per large room: $" + priceLarge);
            Console.WriteLine("Cost: $" + cost);
            Console.WriteLine("Tax: $" + tax);
            Console.WriteLine("=================================");
            Console.WriteLine("Total estimate: $" + total);
            Console.WriteLine("This estimate is valid for 30 days");
        }
    }
}
