using System;
using System.Xml.Serialization;
using Todo.AddTodo;
using Todo.RemoveTodo;
using Todo.ShowTodos;

namespace Todo
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                
                Console.WriteLine("\n=== TO DO ===");
                Console.WriteLine("\n[1] Show todoos");
                Console.WriteLine("\n[2] Add todo");
                Console.WriteLine("\n[3] Remove todo");
                Console.Write("\nYour choice (Q = Quit): "); string choice = Console.ReadLine().Trim().ToLower();
                if (choice == "q")
                {
                    break;
                }

                switch (choice)
                {
                    case "1":
                        ShowAllTodos.ShowTodos();
                        break;
                    case "2":
                        AddTodos.AddTodo();
                        break;
                    case "3":
                        RemoveTodos.RemoveTodo();
                        break;
                    default:
                        Console.WriteLine("\nInvalid choice, press any key to try again");
                        Console.ReadKey();
                        break;
                }
            }
        }
    }
}