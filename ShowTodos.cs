using System;
using Todo.AddTodo;

namespace Todo.ShowTodos
{
    class ShowAllTodos
    {
        public static void ShowTodos()
        {
            Console.Clear();
            Console.WriteLine("\n=== SHOW ALL TODOS ===");

            string fil = AddTodos.fil;
            if (!File.Exists(fil))
            {
                File.Create(fil).Close();
            }

            string[] todos = File.ReadAllLines(fil);

            if (todos.Length == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nNo todos added!");
                Console.ResetColor();                   
                Console.WriteLine("\n Press any key to return to the main menu");
                Console.ReadKey();
            }
            else
            {
                for (int i = 0; i < todos.Length; i++)
                {
                    Console.WriteLine($"\n{i + 1}. {todos[i]}");
                }

                Console.WriteLine("\n Press any key to return to the main menu");
                Console.ReadKey();
            }

        }
    }
}