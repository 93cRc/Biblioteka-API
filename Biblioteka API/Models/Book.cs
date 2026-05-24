using System.ComponentModel.DataAnnotations;

namespace Biblioteka_API.Models {
	public class Book {
		public long Id { get; set; }

		[Required]
		[MaxLength(255)]
		public string Title { get; set; } = string.Empty;

		public int Year { get; set; }

		public long AuthorId { get; set; }
		public Author Author { get; set; } = null!;
	}
}