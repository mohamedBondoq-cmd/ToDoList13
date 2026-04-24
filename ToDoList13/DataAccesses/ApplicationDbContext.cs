using Microsoft.EntityFrameworkCore;
using ToDoList13.Models;

namespace ToDoList13.DataAccesses
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<TODO> Tasks { get; set; }
        public DbSet<User> Users { get; set; }
        override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=ToDoTask13;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;");
        }
    }
}
