using System.Data;
using System.Diagnostics.Tracing;

namespace Basics
{
    internal class Program
    {

        static void Main(string[] args)
        {
            double pi = 3.14;
            bool learning = true;

            string firstName = "Caro";

            string favouriteFilm = "Perfume";
            favouriteFilm = "HSM";

            Console.WriteLine(favouriteFilm);
            printGreeting(firstName);

            Console.WriteLine(Calculation(3, 5));
            GetLength(" Caro", 5);

            Book book = new Book("Wuthering heights", 245);
            int newPage = book.TurnPage(155);
            Console.WriteLine(newPage);
            Console.WriteLine(book.Title);

        }

        //private method = camelCase 
        private static void printGreeting(string name)
        {
            Console.WriteLine("My name is" + name);
        }

        public static int Calculation(int a, int b)
        {
            return a - b;
        }

        private static bool GetLength(string input, int longueur)
        {
            return input.Length > longueur;
            Console.WriteLine(GetLength);
        }
    }
}
