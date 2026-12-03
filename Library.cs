namespace LibrarySystem
{
    public class Library
    {
        private readonly Dictionary<int, Book> _books = new Dictionary<int, Book>();
        private readonly Dictionary<int, User> _users = new Dictionary<int, User>();

        public string Name { get; }

        public Library(string name)
        {
            Name = string.IsNullOrWhiteSpace(name) ? "Бібліотека" : name.Trim();
        }

        public bool AddBook(Book book)
        {
            if (book == null)
            {
                Logger.Error("Неможливо додати порожню книгу.");
                return false;
            }
            if (_books.ContainsKey(book.Id))
            {
                Logger.Error($"Книга з ідентифікатором #{book.Id} вже існує в бібліотеці.");
                return false;
            }

            _books.Add(book.Id, book);
            Logger.Success($"Книгу додано: \"{book.Title}\" — {book.Author} (#{book.Id}).");
            return true;
        }

        public bool AddUser(User user)
        {
            if (user == null)
            {
                Logger.Error("Неможливо додати порожнього користувача.");
                return false;
            }
            if (_users.ContainsKey(user.Id))
            {
                Logger.Error($"Користувач з ідентифікатором #{user.Id} вже існує.");
                return false;
            }

            _users.Add(user.Id, user);
            Logger.Success($"Користувача додано: {user.Name} (#{user.Id}).");
            return true;
        }

        public Book? FindBook(int bookId) => _books.TryGetValue(bookId, out var book) ? book : null;

        public User? FindUser(int userId) => _users.TryGetValue(userId, out var user) ? user : null;

        public bool IsBookAvailable(int bookId)
        {
            var book = FindBook(bookId);
            if (book == null)
            {
                Logger.Error($"Книгу з ідентифікатором #{bookId} не знайдено.");
                return false;
            }

            if (book.IsAvailable)
                Logger.Info($"Книга \"{book.Title}\" (#{book.Id}) доступна для оренди.");
            else
                Logger.Info($"Книга \"{book.Title}\" (#{book.Id}) недоступна — її орендує {DescribeRenter(book)}.");

            return book.IsAvailable;
        }

        public bool RentBook(int userId, int bookId)
        {
            var user = FindUser(userId);
            if (user == null)
            {
                Logger.Error($"Видача неможлива: користувача #{userId} не знайдено.");
                return false;
            }

            var book = FindBook(bookId);
            if (book == null)
            {
                Logger.Error($"Видача неможлива: книгу #{bookId} не знайдено.");
                return false;
            }

            if (!book.IsAvailable)
            {
                string reason = book.RentedByUserId == user.Id
                    ? "ця книга вже орендована цим користувачем"
                    : $"книгу вже орендує {DescribeRenter(book)}";
                Logger.Error($"Видача неможлива: {user.Name} не може взяти \"{book.Title}\" — {reason}.");
                return false;
            }

            book.MarkAsRented(user.Id);
            user.AddRentedBook(book);

            Logger.Success($"Книгу \"{book.Title}\" (#{book.Id}) видано користувачу {user.Name} (#{user.Id}).");
            return true;
        }

        public bool ReturnBook(int userId, int bookId)
        {
            var user = FindUser(userId);
            if (user == null)
            {
                Logger.Error($"Повернення неможливе: користувача #{userId} не знайдено.");
                return false;
            }

            var book = FindBook(bookId);
            if (book == null)
            {
                Logger.Error($"Повернення неможливе: книгу #{bookId} не знайдено.");
                return false;
            }

            if (!user.HasBook(book.Id) || book.RentedByUserId != user.Id)
            {
                Logger.Error($"Повернення неможливе: {user.Name} не орендував(ла) книгу \"{book.Title}\".");
                return false;
            }

            book.MarkAsReturned();
            user.RemoveRentedBook(book);

            Logger.Success($"Користувач {user.Name} (#{user.Id}) повернув(ла) книгу \"{book.Title}\" (#{book.Id}).");
            return true;
        }

        public IReadOnlyList<Book> GetAllBooks() => _books.Values.OrderBy(b => b.Id).ToList();

        public IReadOnlyList<Book> GetAvailableBooks() => _books.Values.Where(b => b.IsAvailable).OrderBy(b => b.Id).ToList();

        public IReadOnlyList<Book> GetRentedBooks() => _books.Values.Where(b => !b.IsAvailable).OrderBy(b => b.Id).ToList();

        public IReadOnlyList<User> GetAllUsers() => _users.Values.OrderBy(u => u.Id).ToList();

        public void PrintAllBooks() => PrintList("Усі книги", GetAllBooks());

        public void PrintAvailableBooks() => PrintList("Доступні книги", GetAvailableBooks());

        public void PrintRentedBooks() => PrintList("Книги в оренді", GetRentedBooks());

        public void PrintAllUsers() => PrintList("Користувачі", GetAllUsers());

        private static void PrintList<T>(string title, IReadOnlyList<T> items)
        {
            Console.WriteLine($"--- {title} ({items.Count}) ---");
            if (items.Count == 0)
                Console.WriteLine("  (список порожній)");
            foreach (var item in items)
                Console.WriteLine("  " + item);
            Console.WriteLine();
        }

        private string DescribeRenter(Book book)
        {
            if (book.RentedByUserId is int id && FindUser(id) is User renter)
                return $"{renter.Name} (#{renter.Id})";
            return "інший користувач";
        }
    }
}
