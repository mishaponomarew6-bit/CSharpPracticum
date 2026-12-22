using System;
using System.Diagnostics;
using System.Text;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2
{
    /// <summary>
    /// Задание 17. Сравнение производительности конкатенации строк
    /// через + и через StringBuilder.
    /// </summary>
    public class Task17_StringBuilderBenchmark : ITask
    {
        /// <inheritdoc />
        public string Title => "StringBuilder vs конкатенация (замер)";

        /// <inheritdoc />
        public string Description =>
            "Собрать строку из 10 000 чисел двумя способами — через + и через StringBuilder — " +
            "замерить время каждого через Stopwatch и объяснить разницу.";

        /// <inheritdoc />
        public string[] Requirements => new[]
        {
            "Собрать строку из 10 000 (или 100 000) чисел двумя способами",
            "Замерить время каждого через Stopwatch",
            "Вывести оба времени и разницу",
            "Объяснить в комментарии, почему StringBuilder быстрее"
        };

        /// <inheritdoc />
        public void Run()
        {
            const int count = 10_000;

            var sw = new Stopwatch();

            // Способ 1: конкатенация через +
            sw.Start();
            string concatResult = ConcatWithPlus(count);
            sw.Stop();
            TimeSpan concatTime = sw.Elapsed;

            // Способ 2: StringBuilder
            sw.Restart();
            string builderResult = ConcatWithStringBuilder(count);
            sw.Stop();
            TimeSpan builderTime = sw.Elapsed;

            Console.WriteLine($"Количество чисел: {count}");
            Console.WriteLine($"Конкатенация через +:  {concatTime.TotalMilliseconds:F2} мс");
            Console.WriteLine($"StringBuilder:         {builderTime.TotalMilliseconds:F2} мс");
            Console.WriteLine($"Разница:               {(concatTime - builderTime).TotalMilliseconds:F2} мс");
            Console.WriteLine($"Содержимое совпадает:  {concatResult == builderResult}");
        }

        /// <summary>
        /// Собирает строку из чисел 0..count-1 через конкатенацию оператором +.
        /// </summary>
        private static string ConcatWithPlus(int count)
        {
            // ВАЖНО: каждый вызов += создаёт НОВУЮ строку в куче
            // и копирует туда всё предыдущее содержимое.
            // Итого O(n^2) копирований.
            string result = string.Empty;
            for (int i = 0; i < count; i++)
            {
                result += i.ToString() + ";";
            }
            return result;
        }

        /// <summary>
        /// Собирает строку из чисел 0..count-1 через StringBuilder.
        /// </summary>
        private static string ConcatWithStringBuilder(int count)
        {
            // StringBuilder использует внутренний изменяемый буфер (char[]),
            // который расширяется амортизированно (обычно удвоением).
            // Итого O(n) копирований.
            var sb = new StringBuilder(capacity: count * 4);
            for (int i = 0; i < count; i++)
            {
                sb.Append(i);
                sb.Append(';');
            }
            return sb.ToString();
        }

        /*
         * Почему StringBuilder быстрее:
         *
         * 1. string — неизменяемый (immutable) тип. Каждая операция "+"
         *    создаёт новую строку в куче и копирует в неё все символы
         *    из двух операндов. При добавлении n символов по одному
         *    суммарный объём копирований ~ n^2 / 2.
         *
         * 2. StringBuilder хранит изменяемый буфер char[]. Append дописывает
         *    символы в свободное место; при переполнении буфер расширяется
         *    (обычно в 2 раза), что даёт амортизированно O(1) на один Append.
         *    Итого O(n) на всю сборку строки.
         *
         * 3. Дополнительный бонус: при конкатенации создаётся много мусора
         *    для GC, что тоже стоит времени.
         */
    }
}