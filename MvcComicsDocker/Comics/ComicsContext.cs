using Microsoft.EntityFrameworkCore;
using MvcComicsDocker.Models;

namespace MvcComicsDocker.Comics
{
    public class ComicsContext: DbContext
    {
        public ComicsContext(DbContextOptions<ComicsContext> options)
            : base(options) { }
        public DbSet<Comic> Comics { get; set; }
    }
}
