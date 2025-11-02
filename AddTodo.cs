using System;
using System.Numerics;
using System.Security.Cryptography.X509Certificates;

namespace Todo.AddTodo
{
    public class AddTodos
    {
        public static string fil = "txtfil.txt";
        public static void AddTodo()
        {
            Console.Clear();
            Console.WriteLine("\n=== ADD TODO ===");
            Console.WriteLine("\nAdd todo");
            Console.Write("\n| "); string todo = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(todo))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nInvalid input! Field can't be empty");
                Console.ResetColor();
                Console.WriteLine("\n Press any key to return to the main menu");
                Console.ReadKey();
                return;
            }
            using (StreamWriter sw = new StreamWriter(fil, true))
            {
                sw.WriteLine(DateTime.Now + "-- " + todo);
            }
            Thread.Sleep(1000);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nTodo addes!");
            Console.ResetColor();
            Console.WriteLine("\n Press any key to return to the main menu");
            Console.ReadKey();
        }
    }
}