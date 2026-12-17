using CSharpPracticum.Common;

namespace CSharpPracticum.Menu;

/// <summary>
/// Меню одного уровня: список заданий, запуск, возврат.
/// </summary>
public class LevelMenu
{
    private readonly string _levelName;
    private readonly ITask[] _tasks;
    private readonly int _startNumber;

    public LevelMenu(string levelName, ITask[] tasks, int startNumber)
    {
        _levelName = levelName;
        _tasks = tasks;
        _startNumber = startNumber;
    }

    /// <summary>Запускает цикл меню уровня.</summary>
    public void Run()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine($"--- {_levelName} ---");
            for (int i = 0; i < _tasks.Length; i++)
            {
                Console.WriteLine($"{_startNumber + i}. {_tasks[i].Title}");
            }
            Console.WriteLine("0. Назад");
            Console.Write("\nВыберите задание: ");

            string? input = Console.ReadLine();
            if (input is null or "0" or "q") return;

            if (!int.TryParse(input, out int choice) ||
                choice < _startNumber ||
                choice >= _startNumber + _tasks.Length)
            {
                Console.WriteLine("Неверный номер. Нажмите Enter...");
                Console.ReadLine();
                continue;
            }

            ITask task = _tasks[choice - _startNumber];
            RunTask(task);
        }
    }

    private static void RunTask(ITask task)
    {
        Console.Clear();
        Console.WriteLine(new string('=', 50));
        Console.WriteLine($"Задание. {task.Title}");
        Console.WriteLine(new string('-', 50));
        Console.WriteLine("Описание:");
        Console.WriteLine($"  {task.Description}");
        Console.WriteLine();
        Console.WriteLine("Требования:");
        foreach (string req in task.Requirements)
            Console.WriteLine($"  - {req}");
        Console.WriteLine(new string('-', 50));
        Console.WriteLine("[запуск решения...]");
        Console.WriteLine();

        try
        {
            task.Run();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка выполнения: {ex.Message}");
        }

        Console.WriteLine();
        Console.WriteLine("Нажмите Enter для возврата в меню...");
        Console.ReadLine();
    }
}