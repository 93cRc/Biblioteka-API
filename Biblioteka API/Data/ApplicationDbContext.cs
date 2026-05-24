using Microsoft.EntityFrameworkCore;
using Biblioteka_API.Models;

namespace Biblioteka_API.Data {
	public class ApplicationDbContext : DbContext {
		public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
			: base(options) {
		}

		public DbSet<Author> Authors { get; set; } = default!;
		public DbSet<Book> Books { get; set; } = default!;

		protected override void OnModelCreating(ModelBuilder modelBuilder) {
			modelBuilder.Entity<Author>()
				.HasMany(a => a.Books)
				.WithOne(b => b.Author)
				.HasForeignKey(b => b.AuthorId)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<Author>()
				.Property(a => a.FirstName)
				.IsRequired();

			modelBuilder.Entity<Author>()
				.Property(a => a.LastName)
				.IsRequired();

			modelBuilder.Entity<Book>()
				.Property(b => b.Title)
				.IsRequired();
		}
	}
}