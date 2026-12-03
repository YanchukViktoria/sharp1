namespace LibrarySystem
{
    public class Book
    {
        public int Id { get; }
        public string Title { get; }
        public string Author { get; }

        public int? RentedByUserId { get; private set; }

        public bool IsAvailable => RentedByUserId == null;

        public Book(int id, string title, string author)
        {
            if (id <= 0)
                throw new ArgumentException("Ідентифікатор книги має бути додатним числом.", nameof(id));
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Назва книги не може бути порожньою.", nameof(title));
            if (string.IsNullOrWhiteSpace(author))
                throw new ArgumentException("Автор книги не може бути порожнім.", nameof(author));

            Id = id;
            Title = title.Trim();
            Author = author.Trim();
        }

        internal void MarkAsRented(int userId)
        {
            if (!IsAvailable)
                throw new InvalidOperationException($"Книга \"{Title}\" вже орендована.");
            RentedByUserId = userId;
        }

        internal void MarkAsReturned()
        {
            RentedByUserId = null;
        }

        public override string ToString()
        {
            string status = IsAvailable ? "доступна" : $"в оренді (користувач #{RentedByUserId})";
            return $"[#{Id}] \"{Title}\" — {Author} | {status}";
        }
    }
}
