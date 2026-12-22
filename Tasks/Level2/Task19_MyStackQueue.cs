using System;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2
{
    /// <summary>
    /// Задание 19. Реализация собственных стека и очереди на массиве.
    /// </summary>
    public class Task19_MyStackQueue : ITask
    {
        /// <inheritdoc />
        public string Title => "Свой стек/очередь на массиве";

        /// <inheritdoc />
        public string Description =>
            "Реализовать MyStack<T> и MyQueue<T> на массиве с расширением " +
            "внутреннего массива и обработкой пустой коллекции.";

        /// <inheritdoc />
        public string[] Requirements => new[]
        {
            "Стек: Push, Pop, Peek, Count, IsEmpty",
            "Очередь: Enqueue, Dequeue, Peek, Count, IsEmpty",
            "При переполнении — расширять внутренний массив (удвоение)",
            "Pop/Dequeue на пустой коллекции — бросать InvalidOperationException"
        };

        /// <inheritdoc />
        public void Run()
        {
            Console.WriteLine("=== MyStack<int> ===");
            var stack = new MyStack<int>();
            stack.Push(1);
            stack.Push(2);
            stack.Push(3);
            Console.WriteLine($"Count = {stack.Count}, Peek = {stack.Peek()}");
            Console.WriteLine($"Pop = {stack.Pop()}");
            Console.WriteLine($"Pop = {stack.Pop()}");
            Console.WriteLine($"IsEmpty = {stack.IsEmpty()}");
            Console.WriteLine($"Pop = {stack.Pop()}");
            Console.WriteLine($"IsEmpty = {stack.IsEmpty()}");

            try
            {
                stack.Pop();
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Ожидаемое исключение: {ex.Message}");
            }

            Console.WriteLine();
            Console.WriteLine("=== MyQueue<string> ===");
            var queue = new MyQueue<string>();
            queue.Enqueue("a");
            queue.Enqueue("b");
            queue.Enqueue("c");
            Console.WriteLine($"Count = {queue.Count}, Peek = {queue.Peek()}");
            Console.WriteLine($"Dequeue = {queue.Dequeue()}");
            Console.WriteLine($"Dequeue = {queue.Dequeue()}");
            Console.WriteLine($"IsEmpty = {queue.IsEmpty()}");
            Console.WriteLine($"Dequeue = {queue.Dequeue()}");
            Console.WriteLine($"IsEmpty = {queue.IsEmpty()}");

            try
            {
                queue.Dequeue();
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Ожидаемое исключение: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Собственный стек на массиве (LIFO).
    /// </summary>
    public class MyStack<T>
    {
        private T[] _items;
        private int _count;

        /// <summary>Количество элементов в стеке.</summary>
        public int Count => _count;

        /// <summary>Создаёт пустой стек с начальной ёмкостью 4.</summary>
        public MyStack(int capacity = 4)
        {
            if (capacity < 1) capacity = 4;
            _items = new T[capacity];
            _count = 0;
        }

        /// <summary>Проверяет, пуст ли стек.</summary>
        public bool IsEmpty() => _count == 0;

        /// <summary>Добавляет элемент на вершину стека.</summary>
        public void Push(T item)
        {
            if (_count == _items.Length)
            {
                Resize(_items.Length * 2);
            }
            _items[_count++] = item;
        }

        /// <summary>Удаляет и возвращает верхний элемент стека.</summary>
        /// <exception cref="InvalidOperationException">Стек пуст.</exception>
        public T Pop()
        {
            if (IsEmpty())
                throw new InvalidOperationException("Стек пуст.");

            T item = _items[--_count];
            _items[_count] = default!;
            return item;
        }

        /// <summary>Возвращает верхний элемент без удаления.</summary>
        /// <exception cref="InvalidOperationException">Стек пуст.</exception>
        public T Peek()
        {
            if (IsEmpty())
                throw new InvalidOperationException("Стек пуст.");

            return _items[_count - 1];
        }

        private void Resize(int newCapacity)
        {
            var newArray = new T[newCapacity];
            Array.Copy(_items, newArray, _count);
            _items = newArray;
        }
    }

    /// <summary>
    /// Собственная очередь на массиве (FIFO) с циклическим буфером.
    /// </summary>
    public class MyQueue<T>
    {
        private T[] _items;
        private int _head;
        private int _tail;
        private int _count;

        /// <summary>Количество элементов в очереди.</summary>
        public int Count => _count;

        /// <summary>Создаёт пустую очередь с начальной ёмкостью 4.</summary>
        public MyQueue(int capacity = 4)
        {
            if (capacity < 1) capacity = 4;
            _items = new T[capacity];
            _head = 0;
            _tail = 0;
            _count = 0;
        }

        /// <summary>Проверяет, пуста ли очередь.</summary>
        public bool IsEmpty() => _count == 0;

        /// <summary>Добавляет элемент в конец очереди.</summary>
        public void Enqueue(T item)
        {
            if (_count == _items.Length)
            {
                Resize(_items.Length * 2);
            }
            _items[_tail] = item;
            _tail = (_tail + 1) % _items.Length;
            _count++;
        }

        /// <summary>Удаляет и возвращает элемент из начала очереди.</summary>
        /// <exception cref="InvalidOperationException">Очередь пуста.</exception>
        public T Dequeue()
        {
            if (IsEmpty())
                throw new InvalidOperationException("Очередь пуста.");

            T item = _items[_head];
            _items[_head] = default!;
            _head = (_head + 1) % _items.Length;
            _count--;
            return item;
        }

        /// <summary>Возвращает первый элемент без удаления.</summary>
        /// <exception cref="InvalidOperationException">Очередь пуста.</exception>
        public T Peek()
        {
            if (IsEmpty())
                throw new InvalidOperationException("Очередь пуста.");

            return _items[_head];
        }

        private void Resize(int newCapacity)
        {
            var newArray = new T[newCapacity];
            for (int i = 0; i < _count; i++)
            {
                newArray[i] = _items[(_head + i) % _items.Length];
            }
            _items = newArray;
            _head = 0;
            _tail = _count;
        }
    }
}