using System.Text.Json.Serialization;

namespace Biblioteka_API.DTOs {
	public class BookReadDto {
		[JsonPropertyName("id")]
		public long Id { get; set; }

		[JsonPropertyName("title")]
		public string Title { get; set; } = string.Empty;

		[JsonPropertyName("year")]
		public int Year { get; set; }

		[JsonPropertyName("author")]
		public AuthorReadDto Author { get; set; } = null!;
	}
}