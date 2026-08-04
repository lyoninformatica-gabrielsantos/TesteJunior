using TesteJunior.Domain.Clientes;
using TesteJunior.Infrastructure.Data;

namespace TesteJunior.Infrastructure.Clientes;

public class ClienteRepository : IClienteRepository
{
    private readonly ApplicationDbContext _context;

    public ClienteRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AdicionarAsync(Cliente cliente)
    {
        await _context.Clientes.AddAsync(cliente);
    }
}
