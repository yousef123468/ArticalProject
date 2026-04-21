using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using BooksProject.Core;

namespace BooksProject.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {
        public DbSet<BooksProject.Core.Category> Category { get; set; } = default!;
        public DbSet<BooksProject.Core.Author> Author { get; set; } = default!;
        public DbSet<BooksProject.Core.AuthorPost> AuthorPost { get; set; } = default!;
    }
}
