using System.Text;

namespace LibrarySystem
{
    public static class Program
    {
        public static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            var library = new Library("Міська бібліотека");
            Console.WriteLine($"Система \"{library.Name}\"");

            Logger.Step("1. Початкове наповнення системи");

            library.AddBook(new Book(1, "Кобзар", "Тарас Шевченко"));
            library.AddBook(new Book(2, "Лісова пісня", "Леся Українка"));
            library.AddBook(new Book(3, "Тіні забутих предків", "Михайло Коцюбинський"));
            library.AddBook(new Book(4, "Захар Беркут", "Іван Франко"));
            library.AddBook(new Book(5, "Місто", "Валер'ян Підмогильний"));

            library.AddUser(new User(1, "Олена Коваленко"));
            library.AddUser(new User(2, "Андрій Шевчук"));
            library.AddUser(new User(3, "Марія Бондар"));

            library.AddBook(new Book(1, "Інша книга", "Інший автор"));

            library.PrintAllBooks();
            library.PrintAllUsers();

            Logger.Step("2. Перегляд доступних книг");
            library.PrintAvailableBooks();

            Logger.Step("3. Видача книги користувачеві");
            library.IsBookAvailable(2);
            library.RentBook(userId: 1, bookId: 2);
            library.RentBook(userId: 2, bookId: 4);

            Logger.Step("4. Спроба повторно видати вже орендовану книгу");
            library.IsBookAvailable(2);
            library.RentBook(userId: 3, bookId: 2);
            library.RentBook(userId: 1, bookId: 2);

            Logger.Step("5. Перевірка помилкових операцій");
            library.RentBook(userId: 1, bookId: 99);
            library.RentBook(userId: 42, bookId: 1);
            library.IsBookAvailable(99);
            library.ReturnBook(userId: 3, bookId: 2);
            library.ReturnBook(userId: 3, bookId: 1);

            Logger.Step("6. Поточний стан бібліотеки");
            library.PrintRentedBooks();
            library.PrintAvailableBooks();
            library.PrintAllUsers();

            Logger.Step("7. Повернення книги");
            library.ReturnBook(userId: 1, bookId: 2);
            library.ReturnBook(userId: 1, bookId: 2);

            Logger.Step("8. Повторна перевірка доступності книги");
            library.IsBookAvailable(2);
            library.RentBook(userId: 3, bookId: 2);

            Logger.Step("9. Підсумковий стан");
            library.PrintAllBooks();
            library.PrintAvailableBooks();
            library.PrintRentedBooks();
            library.PrintAllUsers();
        }
    }
}
