using System;
using CSharpPracticum.Tasks.Level3;
using Xunit;

namespace CSharpPracticum.Tests
{
    public class Task45_LibraryTests
    {
        [Fact]
        public void BorrowBook_MarksBookUnavailable()
        {
            var lib = new Library();
            var book = new Book("Книга", "Автор");
            var reader = new Reader("Иван");
            lib.AddBook(book);

            lib.BorrowBook(reader, book);

            Assert.False(book.IsAvailable);
            Assert.Single(reader.BorrowedBooks);
        }

        [Fact]
        public void BorrowBook_AlreadyBorrowed_Throws()
        {
            var lib = new Library();
            var book = new Book("Книга", "Автор");
            var r1 = new Reader("Иван");
            var r2 = new Reader("Мария");
            lib.AddBook(book);
            lib.BorrowBook(r1, book);

            Assert.Throws<InvalidOperationException>(() => lib.BorrowBook(r2, book));
        }

        [Fact]
        public void BorrowBook_LimitExceeded_Throws()
        {
            var lib = new Library();
            var reader = new Reader("Иван");
            for (int i = 0; i < 4; i++)
                lib.AddBook(new Book($"Книга {i}", "Автор"));

            for (int i = 0; i < 3; i++)
                lib.BorrowBook(reader, lib.GetBooksForTest()[i]);

            var fourthBook = lib.GetBooksForTest()[3];
            Assert.Throws<InvalidOperationException>(() => lib.BorrowBook(reader, fourthBook));
        }

        [Fact]
        public void ReturnBook_MarksBookAvailable()
        {
            var lib = new Library();
            var book = new Book("Книга", "Автор");
            var reader = new Reader("Иван");
            lib.AddBook(book);
            lib.BorrowBook(reader, book);

            lib.ReturnBook(reader, book);

            Assert.True(book.IsAvailable);
            Assert.Empty(reader.BorrowedBooks);
        }

        [Fact]
        public void ReturnBook_NotBorrowed_Throws()
        {
            var lib = new Library();
            var book = new Book("Книга", "Автор");
            var reader = new Reader("Иван");
            lib.AddBook(book);

            Assert.Throws<InvalidOperationException>(() => lib.ReturnBook(reader, book));
        }
    }
}
