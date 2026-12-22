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
        new Task17_StringBuilderBenchmark(),
        new Task18_TryParseVsTryCatch(),
        new Task19_MyStackQueue(),
        new Task20_Generics(),
        new Task21_DayOfWeekEnum(),
        new Task22_ParamsOverload(),
        new Task23_Nullable(),
        new Task24_Animals(),
        new Task25_Shapes(),
        new Task26_DiscountStrategy(),
        new Task27_StudentSorting(),
        new Task28_Point(),
        new Task29_NotificationFactory(),
        new Task30_BankAccount(),
        new Task31_FileWriterDisposable(),
        new Task32_Temperature(),
        new Task33_EmployeesLinq(),
        new Task34_WordGrouping(),
    ];

    /// <summary>Задания уровня 3 (36–50).</summary>
    public static readonly ITask[] Level3 =
    [
        new Task36_FindDuplicates(),
    ];
}