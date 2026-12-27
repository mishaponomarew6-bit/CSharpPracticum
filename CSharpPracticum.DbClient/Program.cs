using System;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using CSharpPracticum.DbClient;

await Task29.RunAsync();
await Task28.RunAsync();

namespace CSharpPracticum.DbClient
{
    /// <summary>
    /// Задание 28. Подключение к PracticeDB и SELECT через SqlDataReader.
    /// </summary>
    public static class Task28
    {
        /// <summary>Точка входа для задания 28.</summary>
        public static async Task RunAsync()
        {
            string? connectionString = Environment.GetEnvironmentVariable("PRACTICE_DB_CONNECTION");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                Console.WriteLine("Ошибка: переменная окружения PRACTICE_DB_CONNECTION не задана.");
                return;
            }

            const string sql = "SELECT EmployeeName, Salary FROM Employees ORDER BY EmployeeId;";

            try
            {
                await using var connection = new SqlConnection(connectionString);
                await connection.OpenAsync();

                await using var command = new SqlCommand(sql, connection);
                await using SqlDataReader reader = await command.ExecuteReaderAsync();

                Console.WriteLine("Сотрудники из PracticeDB:");
                Console.WriteLine("----------------------------------------");
                while (await reader.ReadAsync())
                {
                    string name = reader.GetString(0);
                    decimal salary = reader.GetDecimal(1);
                    Console.WriteLine($"{name,-25} {salary,12:N2}");
                }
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
