using System;
using System.Collections.Generic;
using System.Linq;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3
{
    /// <summary>
    /// Задание 45. Мини-проект «Библиотека» + юнит-тесты.
    /// </summary>
    public class Task45_Library : ITask
    {
        /// <inheritdoc />
        public string Title => "Мини-проект «Библиотека» + юнит-тесты";

        /// <inheritdoc />
        public string Description =>
            "Реализовать классы Book, Reader, Library с логикой выдачи/возврата книг " +
            "и лимитом 3 книги на читателя. Написать 5+ юнит-тестов (xUnit).";

        /// <inheritdoc />
        public string[] Requirements => new[]
        {
            "Классы: Book (Title, Author, IsAvailable), Reader (Name, BorrowedBooks), Library",
            "Логика: выдача книги читателю, возврат, лимит (не больше 3 книг на читателя)",
            "Обработка: книгу уже выдали, лимит превышен — бросать исключения",
            "Написать 5+ юнит-тестов (xUnit/NUnit) на ключевые сценарии",
            "Все тесты должны проходить"
        };

        /// <inheritdoc />
        public void Run()
        {
            var library = new Library();
            var book1 = new Book("Война и мир", "Л. Толстой");
            var book2 = new Book("Преступление и наказание", "Ф. Достоевский");
            var book3 = new Book("Мастер и Маргарита", "М. Булгаков");
            var book4 = new Book("Евгений Онегин", "А. Пушкин");

            library.AddBook(book1);
            library.AddBook(book2);
            library.AddBook(book3);
            library.AddBook(book4);

            var reader = new Reader("Иван");

            library.BorrowBook(reader, book1);
            library.BorrowBook(reader, book2);
            library.BorrowBook(reader, book3);

            Console.WriteLine($"{reader.Name} взял {reader.BorrowedBooks.Count} книг(и).");

            try
            {
                library.BorrowBook(reader, book4);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Ожидаемая ошибка (лимит): {ex.Message}");
            }

            library.ReturnBook(reader, book1);
            Console.WriteLine($"После возврата: {reader.BorrowedBooks.Count} книг(и).");

            try
            {
                library.ReturnBook(reader, book1);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Ожидаемая ошибка (книга не у читателя): {ex.Message}");
            }
        }
    }

    /// <summary>Книга.</summary>
    public class Book
    {
        /// <summary>Название.</summary>
        public string Title { get; }

        /// <summary>Автор.</summary>
        public string Author { get; }

        /// <summary>Доступна ли книга для выдачи.</summary>
        public bool IsAvailable { get; internal set; } = true;

        /// <summary>Создаёт книгу.</summary>
        public Book(string title, string author)
        {
            Title = title;
            Author = author;
        }

        /// <inheritdoc />
        public override string ToString() => $"{Title} — {Author}";
    }

    /// <summary>Читатель.</summary>
    public class Reader
    {
        /// <summary>Имя.</summary>
        public string Name { get; }

        /// <summary>Список взятых книг.</summary>
        public List<Book> BorrowedBooks { get; } = new();

        /// <summary>Создаёт читателя.</summary>
        public Reader(string name) => Name = name;
    }

    /// <summary>Библиотека.</summary>
    public class Library
    {
        private const int MaxBooksPerReader = 3;
        private readonly List<Book> _books = new();

        /// <summary>Добавляет книгу в библиотеку.</summary>
        public void AddBook(Book book)
        {
            if (book is null) throw new ArgumentNullException(nameof(book));
            _books.Add(book);
        }

        /// <summary>Выдаёт книгу читателю.</summary>
        /// <exception cref="InvalidOperationException">Если книга уже выдана или превышен лимит.</exception>
        public void BorrowBook(Reader reader, Book book)
        {
            if (reader is null) throw new ArgumentNullException(nameof(reader));
            if (book is null) throw new ArgumentNullException(nameof(book));

            if (!book.IsAvailable)
                throw new InvalidOperationException($"Книга «{book.Title}» уже выдана.");

            if (reader.BorrowedBooks.Count >= MaxBooksPerReader)
                throw new InvalidOperationException(
                    $"Читатель {reader.Name} достиг лимита ({MaxBooksPerReader} книги).");

            book.IsAvailable = false;
            reader.BorrowedBooks.Add(book);
        }
        /// <summary>Возвращает копию списка книг (для тестов).</summary>
        public IReadOnlyList<Book> GetBooksForTest() => _books.AsReadOnly();

        /// <summary>Возвращает книгу в библиотеку.</summary>
        /// <exception cref="InvalidOperationException">Если книга не была взята читателем.</exception>
        public void ReturnBook(Reader reader, Book book)
        {
            if (reader is null) throw new ArgumentNullException(nameof(reader));
            if (book is null) throw new ArgumentNullException(nameof(book));

            if (!reader.BorrowedBooks.Contains(book))
                throw new InvalidOperationException(
                    $"Книга «{book.Title}» не числится за читателем {reader.Name}.");

            reader.BorrowedBooks.Remove(book);
            book.IsAvailable = true;
        }
    }
}
