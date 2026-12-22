using System;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2
{
    /// <summary>
    /// Задание 30. Банковский счёт с собственным исключением.
    /// </summary>
    public class Task30_BankAccount : ITask
    {
        /// <inheritdoc />
        public string Title => "BankAccount + свой Exception";

        /// <inheritdoc />
        public string Description =>
            "Реализовать банковский счёт с приватным балансом, методами Deposit/Withdraw " +
            "и собственным исключением InsufficientFundsException.";

        /// <inheritdoc />
        public string[] Requirements => new[]
        {
            "Класс BankAccount с приватным балансом",
            "Методы Deposit(decimal), Withdraw(decimal)",
            "Свой класс InsufficientFundsException : Exception",
            "Withdraw бросает исключение, если сумма больше баланса",
            "Продемонстрировать: успешное снятие и попытку снять больше баланса (с try/catch)"
        };

        /// <inheritdoc />
        public void Run()
        {
            var account = new BankAccount(100m);
            Console.WriteLine($"Начальный баланс: {account.Balance}");

            account.Deposit(50m);
            Console.WriteLine($"После Deposit(50): {account.Balance}");

            account.Withdraw(30m);
            Console.WriteLine($"После Withdraw(30): {account.Balance}");

            try
            {
                account.Withdraw(1000m);
            }
            catch (InsufficientFundsException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
                Console.WriteLine($"Запрошено: {ex.Requested}, доступно: {ex.Available}");
            }

            Console.WriteLine($"Итоговый баланс: {account.Balance}");
        }
    }

    /// <summary>
    /// Исключение, выбрасываемое при недостатке средств на счёте.
    /// </summary>
    public class InsufficientFundsException : Exception
    {
        /// <summary>Запрошенная сумма.</summary>
        public decimal Requested { get; }

        /// <summary>Доступная сумма.</summary>
        public decimal Available { get; }

        /// <summary>
        /// Создаёт исключение с информацией о запрошенной и доступной сумме.
        /// </summary>
        public InsufficientFundsException(decimal requested, decimal available)
            : base($"Недостаточно средств: запрошено {requested}, доступно {available}.")
        {
            Requested = requested;
            Available = available;
        }
    }

    /// <summary>
    /// Банковский счёт.
    /// </summary>
    public class BankAccount
    {
        /// <summary>Текущий баланс счёта.</summary>
        public decimal Balance { get; private set; }

        /// <summary>Создаёт счёт с начальным балансом.</summary>
        public BankAccount(decimal initialBalance = 0m)
        {
            if (initialBalance < 0)
                throw new ArgumentOutOfRangeException(nameof(initialBalance), "Баланс не может быть отрицательным.");
            Balance = initialBalance;
        }

        /// <summary>Пополнить счёт.</summary>
        /// <exception cref="ArgumentOutOfRangeException">Если сумма не положительна.</exception>
        public void Deposit(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "Сумма пополнения должна быть положительной.");
            Balance += amount;
        }

        /// <summary>Снять средства со счёта.</summary>
        /// <exception cref="ArgumentOutOfRangeException">Если сумма не положительна.</exception>
        /// <exception cref="InsufficientFundsException">Если на счёте недостаточно средств.</exception>
        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "Сумма снятия должна быть положительной.");
            if (amount > Balance)
                throw new InsufficientFundsException(amount, Balance);
            Balance -= amount;
        }
    }
}
