using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Biblioteka_API.Models {
	public class Author {
		public long Id { get; set; }

		[Required]
		[MaxLength(100)]
		public string FirstName { get; set; }

		[Required]
		[MaxLength(100)]
		public string LastName { get; set; }

		public ICollection<Book> Books { get; set; } = new List<Book>();
	}
}