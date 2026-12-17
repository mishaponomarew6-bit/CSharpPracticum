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
        new Task02_Primitives(),
        new Task03_Calculator(),
        new Task04_EvenOdd(),
        new Task05_MultiplicationTable(),
        new Task06_DigitSum(),
        new Task07_ReverseString(),
        new Task08_FizzBuzz(),
        new Task09_ArrayStats(),
        new Task10_Sorting(),
        new Task11_MatrixDiagonal(),
        new Task12_Palindrome(),
        new Task13_WordCounter(),
        new Task14_AgeCalculator(),
    ];

    /// <summary>Задания уровня 2 (16–35).</summary>
    public static readonly ITask[] Level2 =
    [
        new Task16_StringExtensions(),
    ];

    /// <summary>Задания уровня 3 (36–50).</summary>
    public static readonly ITask[] Level3 =
    [
        new Task36_FindDuplicates(),
    ];
}