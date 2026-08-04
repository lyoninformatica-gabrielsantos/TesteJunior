using Microsoft.EntityFrameworkCore;
using TesteJunior.Domain.Clientes;

namespace TesteJunior.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Cliente> Clientes { get; set; }
}
