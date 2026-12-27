using System;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace CSharpPracticum.DbClient
{
    /// <summary>
    /// Задание 29. Параметризованный INSERT сотрудника.
    /// </summary>
    public static class Task29
    {
        /// <summary>Точка входа для задания 29.</summary>
        public static async Task RunAsync()
        {
            string? connectionString = Environment.GetEnvironmentVariable("PRACTICE_DB_CONNECTION");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                Console.WriteLine("Ошибка: переменная окружения PRACTICE_DB_CONNECTION не задана.");
                return;
            }

            // Успешная вставка
            await AddEmployeeAsync(connectionString, "Тестовый Сотрудник", 55000m, 1);

            // Вставка с несуществующим отделом — должна упасть с FK violation
            await AddEmployeeAsync(connectionString, "Плохой Сотрудник", 50000m, 999);
        }

        /// <summary>
        /// Добавляет сотрудника через параметризованный INSERT.
        /// </summary>
        public static async Task AddEmployeeAsync(
            string connectionString,
            string name,
            decimal salary,
            int departmentId)
        {
            const string insertSql = @"
INSERT INTO Employees (EmployeeName, Salary, HireDate, DepartmentId)
VALUES (@name, @salary, @hireDate, @deptId);
SELECT SCOPE_IDENTITY();";

            try
            {
                await using var connection = new SqlConnection(connectionString);
                await connection.OpenAsync();

                await using var insertCommand = new SqlCommand(insertSql, connection);
                insertCommand.Parameters.AddWithValue("@name", name);
                insertCommand.Parameters.AddWithValue("@salary", salary);
                insertCommand.Parameters.AddWithValue("@hireDate", DateTime.Today);
                insertCommand.Parameters.AddWithValue("@deptId", departmentId);

                object? newIdObj = await insertCommand.ExecuteScalarAsync();
                int newId = Convert.ToInt32(newIdObj);

                Console.WriteLine($"Вставлен сотрудник: {name}, Salary = {salary}, DepartmentId = {departmentId}, NewId = {newId}");

                // Подтверждение через SELECT
                const string selectSql = @"
SELECT EmployeeId, EmployeeName, Salary, HireDate, DepartmentId
FROM Employees
WHERE EmployeeId = @id;";

                await using var selectCommand = new SqlCommand(selectSql, connection);
                selectCommand.Parameters.AddWithValue("@id", newId);

                await using SqlDataReader reader = await selectCommand.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    Console.WriteLine(
                        $"  Подтверждение: EmployeeId={reader.GetInt32(0)}, " +
                        $"Name={reader.GetString(1)}, " +
                        $"Salary={reader.GetDecimal(2)}, " +
                        $"HireDate={reader.GetDateTime(3):yyyy-MM-dd}, " +
                        $"DepartmentId={reader.GetInt32(4)}");
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"Ошибка SQL при вставке «{name}»: {ex.Message}");
                Console.WriteLine($"  Код ошибки: {ex.Number}");
                if (ex.Number == 547)
                {
                    Console.WriteLine("  (Это нарушение внешнего ключа — DepartmentId не существует.)");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }
}
