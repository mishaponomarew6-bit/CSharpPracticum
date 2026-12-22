using CSharpPracticum.Common;
using CSharpPracticum.Tasks.Level1;
using CSharpPracticum.Tasks.Level2;
using CSharpPracticum.Tasks.Level3;

namespace CSharpPracticum.Menu;

/// <summary>
/// Реестр всех заданий, сгруппированных по уровням.
/// </summary>
public static class TaskRegistry
{
    /// <summary>Задания уровня 1 (1–15).</summary>
    public static readonly ITask[] Level1 =
    [
        new Task01_HelloWorld(),
    ];

    /// <summary>Задания уровня 2 (16–35).</summary>
    public static readonly ITask[] Level2 =
    [
        new Task16_StringExtensions(),
    ];

    /// <summary>Задания уровня 3 (36–50).</summary>
    public static readonly ITask[] Level3 =
    [
        new Task36_Duplicates(),
        new Task37_FibonacciMemo(),
        new Task38_ListVsLinkedList(),
        new Task39_EvenNumbersGenerator(),
        new Task40_AsyncDownload(),
        new Task41_WhenAllParallel(),
        new Task42_Cancellation(),
        new Task43_ExceptionOrder(),
        new Task44_TodoList(),
        new Task45_Library(),
        new Task45_LibraryTests(),
    ];
}
