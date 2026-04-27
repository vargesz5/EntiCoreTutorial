using Humanizer;
using KönyvVizsgaGyak.Data;
using KönyvVizsgaGyak.DTO;
using KönyvVizsgaGyak.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KönyvVizsgaGyak.Controllers
{
    [Route("/api/books")]
    public class BooksController : Controller
    {
        private readonly BooksDbContext _dbContext;
        public BooksController(BooksDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public async Task<IActionResult> GetBooks()
        {
            var book = await _dbContext.Books.Include(x => x.Authors).Select(x => new GetBookDTO
            {
                Title = x.Title,
                ISBN = x.ISBN,
                PublishedYear = x.PublishedYear,
                AuthorName = x.Authors.Name
            }).ToListAsync();
            return Ok(book);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBooksById(int id)
        {
            var book = await _dbContext.Books.Where(x => x.Id == id).FirstOrDefaultAsync();
            if (book == null) return NotFound("null");
            return Ok(new BookDTO
            {
                Title = book.Title,
                ISBN = book.ISBN,
                PublishedYear = book.PublishedYear,
                AuthorId = book.AuthorId
            });
        }

        [HttpPost]
        public async Task<IActionResult> CreateBook(BookDTO dto)
        {
            if (dto == null)
            {
                return NotFound("Dto is null");
            }
            await _dbContext.Books.AddAsync(new Books
            {
                Title = dto.Title,
                ISBN = dto.ISBN,
                PublishedYear = dto.PublishedYear,
                AuthorId = dto.AuthorId,
            });
            await _dbContext.SaveChangesAsync();
            return Created();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> EditBook(int id, BookDTO dto)
        {
            var book = await _dbContext.Books.Where(x => x.Id == id).FirstOrDefaultAsync();
            if (book == null) return NotFound("Invalid id");
            if (dto == null)
            {
                return NotFound("Dto is null");
            }
            book.Title = dto.Title;
            book.ISBN = dto.ISBN;
            book.PublishedYear = dto.PublishedYear;
            book.AuthorId = dto.AuthorId;
            await _dbContext.SaveChangesAsync();
            return Ok(book);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var book = await _dbContext.Books.Where(x => x.Id == id).FirstOrDefaultAsync();
            if (book == null) return NotFound("invalid id");
            _dbContext.Books.Remove(book);
            await _dbContext.SaveChangesAsync();
            return NoContent();
        }
    }
}
