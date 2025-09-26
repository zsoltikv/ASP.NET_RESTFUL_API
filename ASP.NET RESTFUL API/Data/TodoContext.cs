using ASP.NET_RESTFUL_API.Models;
using Microsoft.EntityFrameworkCore;

namespace ASP.NET_RESTFUL_API.Data
{
    public class TodoContext : DbContext
    {

        public TodoContext(DbContextOptions<TodoContext> options)
            : base(options) { }

        public DbSet<TodoItem> TodoItems { get; set; } = null!;

    }

}