using Biblioteka_API.Data;
using Biblioteka_API.DTOs;
using Biblioteka_API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

namespace Bilbioteka_API.Controllers {
	[ApiController]
	[Route("books")]
	public class BooksController : ControllerBase {
		private readonly ApplicationDbContext _context;

		public BooksController(ApplicationDbContext context) {
			_context = context;
		}

		[HttpGet]
		public async Task<ActionResult<IEnumerable<BookReadDto>>> GetBooks([FromQuery] long? authorId) {
			var query = _context.Books
				.Include(b => b.Author)
				.AsQueryable();

			if (authorId.HasValue) {
				query = query.Where(b => b.AuthorId == authorId.Value);
			}

			var books = await query
				.Select(b => new BookReadDto {
					Id = b.Id,
					Title = b.Title,
					Year = b.Year,
					Author = new AuthorReadDto {
						Id = b.Author.Id,
						FirstName = b.Author.FirstName,
						LastName = b.Author.LastName
					}
				})
				.ToListAsync();

			return Ok(books);
		}

		[HttpGet("{id}")]
		public async Task<ActionResult<BookReadDto>> GetBook(long id) {
			var book = await _context.Books
				.Include(b => b.Author)
				.FirstOrDefaultAsync(b => b.Id == id);

			if (book == null)
				return NotFound();

			return Ok(ToReadDto(book));
		}

		[HttpPost]
		public async Task<ActionResult<BookReadDto>> CreateBook(BookCreateDto dto) {
			if (string.IsNullOrWhiteSpace(dto.Title) || dto.Year < 0)
				return BadRequest();

			var author = await _context.Authors.FindAsync(dto.AuthorId);

			if (author == null)
				return BadRequest();

			var book = new Book {
				Title = dto.Title,
				Year = dto.Year,
				AuthorId = dto.AuthorId
			};

			_context.Books.Add(book);
			await _context.SaveChangesAsync();

			book.Author = author;

			var result = ToReadDto(book);

			return CreatedAtAction(nameof(GetBook), new { id = book.Id }, result);
		}

		[HttpPut("{id}")]
		public async Task<IActionResult> UpdateBook(long id, BookCreateDto dto) {
			if (string.IsNullOrWhiteSpace(dto.Title) || dto.Year < 0)
				return BadRequest();

			var book = await _context.Books.FindAsync(id);

			if (book == null)
				return NotFound();

			var authorExists = await _context.Authors.AnyAsync(a => a.Id == dto.AuthorId);

			if (!authorExists)
				return BadRequest();

			book.Title = dto.Title;
			book.Year = dto.Year;
			book.AuthorId = dto.AuthorId;

			await _context.SaveChangesAsync();

			return NoContent();
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteBook(long id) {
			var book = await _context.Books.FindAsync(id);

			if (book == null)
				return NotFound();

			_context.Books.Remove(book);
			await _context.SaveChangesAsync();

			return NoContent();
		}

		private static BookReadDto ToReadDto(Book book) {
			return new BookReadDto {
				Id = book.Id,
				Title = book.Title,
				Year = book.Year,
				Author = new AuthorReadDto {
					Id = book.Author.Id,
					FirstName = book.Author.FirstName,
					LastName = book.Author.LastName
				}
			};
		}
	}
}