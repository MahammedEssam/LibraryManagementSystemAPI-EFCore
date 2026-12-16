using LibraryManagement.BLL;
using LibraryManagement.BLL.DTOs;
using LibraryManagement.DAL.Exceptions;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace LibraryManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly BookBLL _bookBLL;

        public BookController(BookBLL bookBLL)
        {
            _bookBLL = bookBLL;
        }

        // GET: api/books
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var books = await _bookBLL.GetAllBooksAsync();
            return Ok(books);
        }

        // GET: api/books/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var book = await _bookBLL.GetBookByIdAsync(id);
            if (book == null) return NotFound(new { Message = "الكتاب غير موجود." });
            return Ok(book);
        }

        // POST: api/books
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] SaveBookDto dto)
        {

            var newId = await _bookBLL.AddBookAsync(dto);
            var creaded = await _bookBLL.GetBookByIdAsync(newId);

            return CreatedAtAction(nameof(GetById), new { id = newId }, creaded);
            
        }

        // PUT: api/books/{id}
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] SaveBookDto dto)
        {

            var updated = await _bookBLL.UpdateBookAsync(id, dto);
            if (!updated)
                return NotFound(new { Message = "الكتاب غير موجود لتحديثه." });
            return Ok(new {Message = "Book updated successfully."});
        }

        // DELETE: api/book/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _bookBLL.DeleteBookAsync(id);
            if (!result)
            {
                return NotFound(new { Message = "الكتاب غير موجود للحذف." });
            }

            return Ok(new { Message = "Book deleted successfully." });
        }
    }
}
