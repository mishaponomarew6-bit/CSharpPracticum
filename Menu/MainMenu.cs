namespace CSharpPracticum.Menu;

/// <summary>Главное меню практикума.</summary>
public class MainMenu
{
    /// <summary>Запускает главное меню.</summary>
    public void Run()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Практикум по C# ===");
            Console.WriteLine("1. Уровень 1 — Базовый (задания 1–15)");
            Console.WriteLine("2. Уровень 2 — Средний (задания 16–35)");
            Console.WriteLine("3. Уровень 3 — Продвинутый (задания 36–50)");
            Console.WriteLine("0. Выход");
            Console.Write("\nВыберите уровень: ");

            string? input = Console.ReadLine();
            switch (input)
            {
                case "1":
                    new LevelMenu("Уровень 1: Базовый", TaskRegistry.Level1, 1).Run();
                    break;
                case "2":
                    new LevelMenu("Уровень 2: Средний", TaskRegistry.Level2, 16).Run();
                    break;
                case "3":
                    new LevelMenu("Уровень 3: Продвинутый", TaskRegistry.Level3, 36).Run();
                    break;
                case "0":
                case "q":
                    return;
                default:
                    Console.WriteLine("Неверный ввод. Нажмите Enter...");
                    Console.ReadLine();
                    break;
            }
        }
    }
}