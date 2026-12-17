using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>
/// Задание 1. Hello, World + текущая дата.
/// </summary>
public class Task01_HelloWorld : ITask
{
    /// <inheritdoc />
    public string Title => "Hello, World + текущая дата";

    /// <inheritdoc />
    public string Description =>
        "Вывести приветствие и текущую дату, отформатированную как dd.MM.yyyy.";

    /// <inheritdoc />
    public string[] Requirements =>
    [
        "Использовать Console.WriteLine",
        "Дату получить через DateTime.Now",
        "Вывести две строки: приветствие и дату"
    ];

    /// <inheritdoc />
    public void Run()
    {
        Console.WriteLine("Hello, World!");
        Console.WriteLine(DateTime.Now.ToString("dd.MM.yyyy"));
    }
}