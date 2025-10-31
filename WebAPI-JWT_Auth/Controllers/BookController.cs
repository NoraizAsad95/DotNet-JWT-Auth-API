using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using WebAPI_JWT_Auth.DTO;
using WebAPI_JWT_Auth.Models;

namespace WebAPI_JWT_Auth.Controllers
{
    [Authorize(Roles = "User")]
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly DbContextJWT _context;

        public BookController(DbContextJWT context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetData()
        {
            var list = await _context.Books.Include(b => b.Author).ToListAsync();
            var bookDTO = list.Select(b => new BookDTO
            {
                BookId = b.BookId,
                Title = b.Title,
                Genre = b.Genre,
                Img = b.Img,
                PublishDate = b.PublishDate,
                AuthorName = b.Author.AuthorName
                //AuthorId = b.AuthorId
            });
            return Ok(bookDTO);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetData(int id)
        {
            var book = await _context.Books.Include(b => b.Author).FirstOrDefaultAsync(b => b.BookId == id);
            if(book == null)
            {
                return NotFound();
            }
            var bookDTO = new BookDTO
            {
                BookId = book.BookId,
                Title = book.Title,
                Genre = book.Genre,
                Img = book.Img,
                PublishDate = book.PublishDate,
                AuthorName = book.Author.AuthorName
            };
            return Ok(bookDTO);
        }

        [HttpPost]
        public async Task<IActionResult> Create(BookDTO Model)
        {
            var book = new Book()
            {
                BookId = Model.BookId,
                Title = Model.Title,
                Genre = Model.Genre,
                Img = Model.Img,
                PublishDate = Model.PublishDate,
                AuthorId = Model.AuthorId
            };
            await _context.Books.AddAsync(book);
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id,BookDTO Model)
        {
            var book = await _context.Books.FindAsync(id);
            if(book == null)
            { 
                return NotFound();
            }
            book.Title = Model.Title;
            book.Genre = Model.Genre;
            book.PublishDate = Model.PublishDate;
            book.AuthorId = Model.AuthorId;

            _context.Entry(book).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return Ok();

        }
    }

}
