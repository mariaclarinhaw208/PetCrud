using Microsoft.EntityFrameworkCore;

namespace PetCrud.Models
{
    public class Context:DbContext
    {
        public Context(DbContextOptions<Context> options) : base(options) 
        { 

        }

        public DbSet<Animal> Animals { get; set; }
    }
}
