namespace LibrarySystem
{
    public class User
    {
        private readonly List<Book> _rentedBooks = new List<Book>();

        public int Id { get; }
        public string Name { get; }

        public IReadOnlyList<Book> RentedBooks => _rentedBooks.AsReadOnly();

        public User(int id, string name)
        {
            if (id <= 0)
                throw new ArgumentException("Ідентифікатор користувача має бути додатним числом.", nameof(id));
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Ім'я користувача не може бути порожнім.", nameof(name));

            Id = id;
            Name = name.Trim();
        }

        public bool HasBook(int bookId) => _rentedBooks.Any(b => b.Id == bookId);

        internal void AddRentedBook(Book book)
        {
            if (HasBook(book.Id))
                throw new InvalidOperationException($"Користувач {Name} вже має книгу \"{book.Title}\".");
            _rentedBooks.Add(book);
        }

        internal void RemoveRentedBook(Book book)
        {
            _rentedBooks.Remove(book);
        }

        public override string ToString()
        {
            string books = _rentedBooks.Count == 0
                ? "немає орендованих книг"
                : "орендовані книги: " + string.Join(", ", _rentedBooks.Select(b => $"\"{b.Title}\" (#{b.Id})"));
            return $"[#{Id}] {Name} | {books}";
        }
    }
}
