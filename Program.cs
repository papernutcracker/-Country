using System;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.CursorVisible = false;

        string[] array1 = { "Ukraine", "Poland", "Germany", "France", "Ukraine", "USA" };
        string[] array2 = { "Poland", "Canada", "USA", "Italy" };

        string[] menuOptions = {
            "1. Difference (elements in Array 1 but not in Array 2)",
            "2. Intersection (common elements in both arrays)",
            "3. Union (all elements from both without duplicates)",
            "4. Distinct (content of Array 1 without duplicates)",
            "5. Exit"
        };

        int selectedIndex = 0;

        while (true)
        {
            Console.Clear();

            DrawData(array1, array2);

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Select an action (use Up/Down arrows and Enter):\n");

            for (int i = 0; i < menuOptions.Length; i++)
            {
                if (i == selectedIndex)
                {
                    Console.BackgroundColor = ConsoleColor.DarkCyan;
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.WriteLine($" > {menuOptions[i]} ");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine($"   {menuOptions[i]} ");
                }
            }

            ConsoleKeyInfo keyInfo = Console.ReadKey(true);

            if (keyInfo.Key == ConsoleKey.UpArrow)
            {
                selectedIndex--;
                if (selectedIndex < 0) selectedIndex = menuOptions.Length - 1;
            }
            else if (keyInfo.Key == ConsoleKey.DownArrow)
            {
                selectedIndex++;
                if (selectedIndex >= menuOptions.Length) selectedIndex = 0;
            }
            else if (keyInfo.Key == ConsoleKey.Enter)
            {
                if (selectedIndex == 4)
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Program terminated. Goodbye!");
                    Console.ResetColor();
                    Console.CursorVisible = true;
                    break;
                }

                // Виконання обраної дії
                ExecuteAction(selectedIndex, array1, array2);
            }
        }
    }
    static void DrawData(string[] arr1, string[] arr2)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("=== INITIAL DATA ===");

        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write("Array 1: ");
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.WriteLine($"[{string.Join(", ", arr1)}]");

        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write("Array 2: ");
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.WriteLine($"[{string.Join(", ", arr2)}]");

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(new string('=', 20) + "\n");
        Console.ResetColor();
    }

    static void ExecuteAction(int index, string[] arr1, string[] arr2)
    {
        Console.Clear();
        DrawData(arr1, arr2);

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("--- RESULT ---");
        Console.ForegroundColor = ConsoleColor.White;

        switch (index)
        {
            case 0:
                var difference = arr1.Except(arr2).ToArray();
                Console.WriteLine("Difference:");
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine(string.Join(", ", difference));
                break;
            case 1:
                var intersection = arr1.Intersect(arr2).ToArray();
                Console.WriteLine("Intersection:");
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine(string.Join(", ", intersection));
                break;
            case 2:
                var union = arr1.Union(arr2).ToArray();
                Console.WriteLine("Union:");
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine(string.Join(", ", union));
                break;
            case 3:
                var distinct = arr1.Distinct().ToArray();
                Console.WriteLine("Distinct elements of Array 1:");
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine(string.Join(", ", distinct));
                break;
        }

        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("Press any key to return to the menu...");
        Console.ResetColor();
        Console.ReadKey(true);
    }
}
