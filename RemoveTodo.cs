using Todo.AddTodo;

namespace Todo.RemoveTodo
{
    public class RemoveTodos
    {
        public static void RemoveTodo()
        {
            Console.Clear();
            Console.WriteLine("\n=== REMOVE TODO ===");

            string fil = AddTodos.fil;

            if (!File.Exists(fil))
            {
                File.Create(fil).Close();
            }

            string[] todos = File.ReadAllLines(fil);
            if (todos.Length == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n");
                Console.ResetColor();
                Console.WriteLine("\n Press any key to return to the main menu");
                Console.ReadKey();
                return;
            }

            for (int i = 0; i < todos.Length; i++)
            {
                Console.WriteLine($"\n{i + 1}. {todos[i]}");
            }
            Console.Write("\n Enter the number of todo you want to remove: "); int index;

            if (int.TryParse(Console.ReadLine(), out index) && index > 0 && index <= todos.Length)
            {
                todos[index - 1] = null;

                File.WriteAllLines(fil, Array.FindAll(todos, t => t != null));

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\nTodo {index} is deleted!");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nInvalid choice!");
                Console.ResetColor();
            }

            Console.WriteLine("\nPress any key to return to the main menu");
            Console.ReadKey();    
        }
    }
}