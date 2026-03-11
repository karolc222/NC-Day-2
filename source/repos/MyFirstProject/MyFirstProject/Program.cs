using MyFirstLibrary;
    
    namespace MyFirstProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(args[0]);
            Console.WriteLine(args[1]);
            Console.WriteLine(args[2]);
            MyFirstLibrary.Class1.Hello();


            //Console.WriteLine("Hello, Gavin!");
            //int age = 40;
            //string name = "Gavin";
            //string film = "Terminator 2";

            Console.WriteLine("My name is " + args[0] + " and my age is " + args[1] + " and my favourite film is " + args[2]);
        }
    }
}