using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3
{
    /// <summary>
    /// Задание 44. Мини-проект «Todo List» с сохранением в JSON.
    /// </summary>
    public class Task44_TodoList : ITask
    {
        /// <inheritdoc />
        public string Title => "Мини-проект «Todo List» (классы + JSON)";

        /// <inheritdoc />
        public string Description =>
            "Консольное приложение для списка задач с CRUD-операциями и сохранением в JSON " +
            "(файл tasks.json). Классы TaskItem, TaskRepository, TaskService.";

        /// <inheritdoc />
        public string[] Requirements => new[]
        {
            "Классы: TaskItem (Id, Title, IsDone), TaskRepository (CRUD), TaskService (бизнес-логика)",
            "CRUD-операции: добавить, вывести все, отметить выполненной, удалить",
            "Сохранение/загрузка через System.Text.Json (файл tasks.json)",
            "Меню с выбором действий",
            "Обработка ошибок (некорректный ввод, отсутствующий файл)"
        };

        /// <inheritdoc />
        public void Run()
        {
            string path = Path.Combine(Path.GetTempPath(), "tasks.json");
            var service = new TaskService(new TaskRepository(path));

            // Демонстрация CRUD без интерактивного меню, чтобы не блокировать общий раннер.
            // В реальном приложении здесь был бы while-цикл с Console.ReadLine().
            Console.WriteLine("Демонстрация работы Todo List:");
            Console.WriteLine($"Файл данных: {path}");

            service.Add("Купить молоко");
            service.Add("Сделать практикум по C#");
            service.Add("Позвонить ментору");

            Console.WriteLine("\nВсе задачи:");
            service.PrintAll();

            service.MarkDone(2);
            Console.WriteLine("\nПосле отметки задачи #2 выполненной:");
            service.PrintAll();

            service.Delete(1);
            Console.WriteLine("\nПосле удаления задачи #1:");
            service.PrintAll();

            // Проверка загрузки из файла (эмуляция нового запуска)
            var reloaded = new TaskService(new TaskRepository(path));
            Console.WriteLine("\nПосле повторной загрузки из JSON:");
            reloaded.PrintAll();

            File.Delete(path);
        }
    }

    /// <summary>Задача в списке дел.</summary>
    public class TaskItem
    {
        /// <summary>Уникальный идентификатор.</summary>
        public int Id { get; set; }

        /// <summary>Название задачи.</summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>Признак выполнения.</summary>
        public bool IsDone { get; set; }

        /// <inheritdoc />
        public override string ToString() =>
            $"[{(IsDone ? "x" : " ")}] #{Id} {Title}";
    }

    /// <summary>Репозиторий задач с сохранением в JSON-файл.</summary>
    public class TaskRepository
    {
        private readonly string _path;
        private readonly JsonSerializerOptions _options = new() { WriteIndented = true };

        /// <summary>Создаёт репозиторий с указанным путём к файлу.</summary>
        public TaskRepository(string path) => _path = path;

        /// <summary>Загружает задачи из файла. Если файла нет — возвращает пустой список.</summary>
        public List<TaskItem> Load()
        {
            if (!File.Exists(_path)) return new List<TaskItem>();
            try
            {
                string json = File.ReadAllText(_path);
                return JsonSerializer.Deserialize<List<TaskItem>>(json, _options) ?? new List<TaskItem>();
            }
            catch (JsonException)
            {
                Console.WriteLine("Ошибка чтения JSON — файл повреждён. Начинаем с пустого списка.");
                return new List<TaskItem>();
            }
        }

        /// <summary>Сохраняет задачи в файл.</summary>
        public void Save(List<TaskItem> tasks)
        {
            string json = JsonSerializer.Serialize(tasks, _options);
            File.WriteAllText(_path, json);
        }
    }

    /// <summary>Бизнес-логика работы со списком задач.</summary>
    public class TaskService
    {
        private readonly TaskRepository _repository;
        private List<TaskItem> _tasks;

        /// <summary>Создаёт сервис и загружает задачи из репозитория.</summary>
        public TaskService(TaskRepository repository)
        {
            _repository = repository;
            _tasks = _repository.Load();
        }

        /// <summary>Добавляет новую задачу.</summary>
        public void Add(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Название задачи не может быть пустым.", nameof(title));

            int nextId = _tasks.Count == 0 ? 1 : _tasks.Max(t => t.Id) + 1;
            _tasks.Add(new TaskItem { Id = nextId, Title = title, IsDone = false });
            _repository.Save(_tasks);
        }

        /// <summary>Отмечает задачу выполненной.</summary>
        public void MarkDone(int id)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id)
                       ?? throw new InvalidOperationException($"Задача #{id} не найдена.");
            task.IsDone = true;
            _repository.Save(_tasks);
        }

        /// <summary>Удаляет задачу по идентификатору.</summary>
        public void Delete(int id)
        {
            int removed = _tasks.RemoveAll(t => t.Id == id);
            if (removed == 0)
                throw new InvalidOperationException($"Задача #{id} не найдена.");
            _repository.Save(_tasks);
        }

        /// <summary>Выводит все задачи в консоль.</summary>
        public void PrintAll()
        {
            if (_tasks.Count == 0)
            {
                Console.WriteLine("  (список пуст)");
                return;
            }
            foreach (var t in _tasks)
            {
                Console.WriteLine($"  {t}");
            }
        }
    }
}
