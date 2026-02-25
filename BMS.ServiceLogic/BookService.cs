using BMS.Models;

namespace BMS.ServiceLogic
{
    public class BookService : IBookService
    {
        private readonly List<Book> _books = new()
        {
            new Book { Id = 1, Title = "C# Basics", Author = "Tech Guru", Price = 29.99m },
            new Book { Id = 2, Title = "Cpp intermediate", Author = "Tech Guru", Price = 29.99m },
            new Book { Id = 3, Title = "C# Advance", Author = "Tech Guru", Price = 29.99m }
        };

        public List<Book> GetAllBooks() => _books;

        public Book? GetBookById(int id) => _books.FirstOrDefault(b => b.Id == id);

        public void AddBook(Book book) => _books.Add(book);

        public Book? UpdateBook(int id, Book updatedBook)
        {
            var existingBook = _books.FirstOrDefault(b => b.Id == id);

            if (existingBook == null)
                return null;

            existingBook.Title = updatedBook.Title;
            existingBook.Author = updatedBook.Author;
            existingBook.Price = updatedBook.Price;

            return existingBook;

        }


        public Book? DeleteBook(int id)
        {
            var book = _books.FirstOrDefault(book => book.Id == id);

            if (book == null)
                return null;

            _books.Remove(book);
            return book;

        }
    }
}