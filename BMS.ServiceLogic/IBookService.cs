using BMS.Models;

namespace BMS.ServiceLogic
{
    public interface IBookService
    {
        List<Book> GetAllBooks();
        Book? GetBookById(int id);
        void AddBook(Book book);



        Book? UpdateBook(int id, Book updatedBook);
        Book? DeleteBook(int id);
    }
}