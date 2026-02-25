using Microsoft.AspNetCore.Mvc;
using BMS.Models;
using BMS.ServiceLogic;
namespace BMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_bookService.GetAllBooks());
        }

        [HttpPost]
        public IActionResult Post(Book book)
        {
            _bookService.AddBook(book);
            return Ok("Book added successfully!");
        }


        [HttpPut("{id}")]
        public IActionResult Update(int id, Book book)
        {
            var updatedBook = _bookService.UpdateBook(id, book);


            if (updatedBook == null)
                return NotFound();

            return Ok(updatedBook);
        }


        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var deletedBook = _bookService.DeleteBook(id);

            if (deletedBook == null)
                return NotFound();

            return Ok(deletedBook);
        }





    }
}