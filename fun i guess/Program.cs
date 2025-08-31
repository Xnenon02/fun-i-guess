namespace fun_i_guess
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            string[] superheros = { "superman", "batman" };
            foreach (string hero in superheros)
            {
                Console.WriteLine($" {hero} räddar världen");
            }
        }
    }
}