using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 16. Методы расширения для string.</summary>
public class Task16_StringExtensions : ITask
{
    public string Title => "Методы расширения для string";
    public string Description => "Написать extension-методы для string.";
    public string[] Requirements => ["IsPalindrome()", "WordCount()", "ReverseString()"];
    public void Run() => Console.WriteLine("Задание 16 будет реализовано позже.");
}