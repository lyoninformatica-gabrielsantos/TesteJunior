namespace TesteJunior.Domain.Clientes;

public interface IClienteRepository
{
    Task AdicionarAsync(Cliente cliente);
}
