namespace TesteJunior.Domain.Pedidos;

public interface IPedidoRepository
{
    Task AdicionarAsync(Pedido pedido);
}
