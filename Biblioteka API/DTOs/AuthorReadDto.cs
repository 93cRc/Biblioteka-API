using System.Text.Json.Serialization;

namespace Biblioteka_API.DTOs {
	public class AuthorReadDto {
		[JsonPropertyName("id")]
		public long Id { get; set; }

		[JsonPropertyName("first_name")]
		public string FirstName { get; set; } = string.Empty;

		[JsonPropertyName("last_name")]
		public string LastName { get; set; } = string.Empty;
	}
}