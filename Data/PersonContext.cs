using Microsoft.EntityFrameworkCore;
using PersonCRUD.Models;

namespace PersonCRUD.Data;

public class PersonContext : DbContext
{
    // Representação da tabela Person no banco de dados
    public DbSet<Person> People { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=person.sqlite");
        base.OnConfiguring(optionsBuilder);
    }
    
}