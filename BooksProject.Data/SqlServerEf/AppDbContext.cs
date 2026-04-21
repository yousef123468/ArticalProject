using Azure.Core.Pipeline;
using BooksProject.Core;
using Microsoft.EntityFrameworkCore;

namespace BooksProject.Data.SqlServerEf
{
    public class AppDbContext : DbContext
    {
       protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=SQL5110.site4now.net;Initial Catalog=db_ac8159_booksdb;User Id=db_ac8159_booksdb_admin;Password=Exex123123123123**;Encrypt=True;timeout=120");
        }

        public DbSet<Category> Category { get; set; }
        public DbSet<Author> Author { get; set; }
        public DbSet<AuthorPost> Authorpost { get; set; }
    }
}
