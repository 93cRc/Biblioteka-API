using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Biblioteka_API.DTOs {
	public class BookCreateDto {
		[Required]
		[JsonPropertyName("title")]
		public string Title { get; set; } = string.Empty;

		[JsonPropertyName("year")]
		public int Year { get; set; }

		[JsonPropertyName("authorId")]
		public long AuthorId { get; set; }
	}
}