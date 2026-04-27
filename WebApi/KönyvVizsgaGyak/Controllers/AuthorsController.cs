using KönyvVizsgaGyak.Data;
using KönyvVizsgaGyak.DTO;
using KönyvVizsgaGyak.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KönyvVizsgaGyak.Controllers
{
    [Route("/api/authors")]
    public class AuthorsController : Controller
    {
        private readonly BooksDbContext _booksDbContext;

        public AuthorsController(BooksDbContext booksDbContext)
        { 
            _booksDbContext = booksDbContext;
        }

        [HttpGet]
        public async Task<IActionResult> GetAuthors()
        {
            var author = await _booksDbContext.Authors.ToListAsync();
            return Ok(author);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAuthorsById(int id)
        {
            var authorId = await _booksDbContext.Authors.Include(x=> x.Books).Where(x=>x.Id == id).FirstOrDefaultAsync();
            return Ok(authorId);
        }

        [HttpPost]
        public async Task<IActionResult> CreateNewAuthor(AuthorDTO dto)
        {
            if (dto == null)
            {
                return NotFound("Dto is null");
            }
            await _booksDbContext.Authors.AddAsync(new Authors
            {
                Name = dto.Name,
                BirthYear = dto.BirthYear,
                Nationality = dto.Nationality
            });
            await _booksDbContext.SaveChangesAsync();
            return Created();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> EditAuthor(int id, AuthorDTO dto)
        {
            if (dto == null)
            {
                return NotFound("Dto is null");
            }
            var author = await _booksDbContext.Authors.Where(x=>x.Id == id).FirstOrDefaultAsync();
            if (author == null) return NotFound("Invalid id");
            if (dto == null)
            {
                return NotFound("Dto is null");
            }
            author.Name = dto.Name;
            author.BirthYear = dto.BirthYear;
            author.Nationality = dto.Nationality;

            await _booksDbContext.SaveChangesAsync();
            return Ok(author);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAuthor(int id) 
        { 
            var author = await _booksDbContext.Authors.Where(x => x.Id == id).FirstOrDefaultAsync();
            if (author == null) return NotFound("invalid id");
            var ifHASbook = await _booksDbContext.Books.Where(x=>x.AuthorId==id).FirstOrDefaultAsync();
            if (ifHASbook != null)
            {
                return BadRequest();
            }
            _booksDbContext.Authors.Remove(author);
            await _booksDbContext.SaveChangesAsync();
            return NoContent();
        }
    }       
}
