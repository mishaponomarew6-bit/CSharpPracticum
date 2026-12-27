using System;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace CSharpPracticum.DbClient
{
    /// <summary>
    /// Задание 30. Мини-отчёт по отделам из C#-приложения.
    /// </summary>
    public static class Task30
    {
        /// <summary>Точка входа для задания 30.</summary>
        public static async Task RunAsync()
        {
            string? connectionString = Environment.GetEnvironmentVariable("PRACTICE_DB_CONNECTION");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                Console.WriteLine("Ошибка: переменная окружения PRACTICE_DB_CONNECTION не задана.");
                return;
            }

            const string sql = @"
SELECT
    d.DepartmentName,
    COUNT(e.EmployeeId) AS EmpCount,
    AVG(e.Salary)       AS AvgSalary
FROM Departments d
LEFT JOIN Employees e ON d.DepartmentId = e.DepartmentId
GROUP BY d.DepartmentName
ORDER BY d.DepartmentName;";

            try
            {
                await using var connection = new SqlConnection(connectionString);
                await connection.OpenAsync();

                await using var command = new SqlCommand(sql, connection);
                await using SqlDataReader reader = await command.ExecuteReaderAsync();

                Console.WriteLine("Отчёт по отделам:");
                Console.WriteLine(new string('-', 60));
                Console.WriteLine($"{"Department",-25} {"EmpCount",10} {"AvgSalary",15}");
                Console.WriteLine(new string('-', 60));

                bool hasRows = false;
                while (await reader.ReadAsync())
                {
                    hasRows = true;
                    string dept = reader.GetString(0);
                    int count = reader.GetInt32(1);
                    decimal avg = reader.IsDBNull(2) ? 0m : reader.GetDecimal(2);

                    Console.WriteLine($"{dept,-25} {count,10} {avg,15:N2}");
                }

                if (!hasRows)
                {
                    Console.WriteLine("(нет данных)");
                }
                Console.WriteLine(new string('-', 60));
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"Ошибка SQL: {ex.Message}");
                Console.WriteLine($"Код ошибки: {ex.Number}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }
}
