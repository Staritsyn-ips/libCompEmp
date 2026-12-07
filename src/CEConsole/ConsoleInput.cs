using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEConsole;

public static class ConsoleInput
{
    public static string ReadString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(input))
            {
                return input.Trim();
            }

            Console.WriteLine("Ошибка: строка не может быть пустой. Попробуйте снова.");
        }
    }

    public static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int result))
            {
                return result;
            }

            Console.WriteLine("Ошибка: необходимо ввести целое число. Попробуйте снова.");
        }
    }

    public static int ReadIntOrCancel(string prompt)
    {
        Console.Write(prompt + " (0 - отмена): ");
        string? input = Console.ReadLine();
        if (int.TryParse(input, out int result))
        {
            return result;
        }
        Console.WriteLine("Некорректный ввод. Возврат в меню.");
        return 0;
    }
}
