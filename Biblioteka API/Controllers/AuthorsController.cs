using Biblioteka_API.Data;
using Biblioteka_API.DTOs;
using Biblioteka_API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

namespace Biblioteka_API.Controllers {
	[ApiController]
	[Route("authors")]
	public class AuthorsController : ControllerBase {
		private readonly ApplicationDbContext _context;

		public AuthorsController(ApplicationDbContext context) {
			_context = context;
		}

		[HttpGet]
		public async Task<ActionResult<IEnumerable<AuthorReadDto>>> GetAuthors() {
			var authors = await _context.Authors
				.Select(a => new AuthorReadDto {
					Id = a.Id,
					FirstName = a.FirstName,
					LastName = a.LastName
				})
				.ToListAsync();

			return Ok(authors);
		}

		[HttpGet("{id}")]
		public async Task<ActionResult<AuthorReadDto>> GetAuthor(long id) {
			var author = await _context.Authors.FindAsync(id);

			if (author == null)
				return NotFound();

			return Ok(new AuthorReadDto {
				Id = author.Id,
				FirstName = author.FirstName,
				LastName = author.LastName
			});
		}

		[HttpPost]
		public async Task<ActionResult<AuthorReadDto>> CreateAuthor(AuthorCreateDto dto) {
			if (string.IsNullOrWhiteSpace(dto.FirstName) ||
				string.IsNullOrWhiteSpace(dto.LastName)) {
				return BadRequest();
			}

			var author = new Author {
				FirstName = dto.FirstName,
				LastName = dto.LastName
			};

			_context.Authors.Add(author);
			await _context.SaveChangesAsync();

			var result = new AuthorReadDto {
				Id = author.Id,
				FirstName = author.FirstName,
				LastName = author.LastName
			};

			return CreatedAtAction(nameof(GetAuthor), new { id = author.Id }, result);
		}

		[HttpPut("{id}")]
		public async Task<IActionResult> UpdateAuthor(long id, AuthorReadDto dto) {
			if (id != dto.Id)
				return BadRequest();

			if (string.IsNullOrWhiteSpace(dto.FirstName) ||
				string.IsNullOrWhiteSpace(dto.LastName)) {
				return BadRequest();
			}

			var author = await _context.Authors.FindAsync(id);

			if (author == null)
				return NotFound();

			author.FirstName = dto.FirstName;
			author.LastName = dto.LastName;

			await _context.SaveChangesAsync();

			return NoContent();
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteAuthor(long id) {
			var author = await _context.Authors.FindAsync(id);

			if (author == null)
				return NotFound();

			_context.Authors.Remove(author);
			await _context.SaveChangesAsync();

			return NoContent();
		}
	}
}