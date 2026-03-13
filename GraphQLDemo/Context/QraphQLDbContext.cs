using GraphQLDemo.Models;
using Microsoft.EntityFrameworkCore;

namespace GraphQLDemo.Context
{
    public class QraphQLDbContext() : DbContext()
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<Department> Departments { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseInMemoryDatabase("GraphQLDemoDb");
            base.OnConfiguring(optionsBuilder);
        }
    }
}
