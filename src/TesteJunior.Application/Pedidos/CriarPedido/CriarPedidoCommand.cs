using TesteJunior.Application.Messaging;

namespace TesteJunior.Application.Pedidos.CriarPedido;

public record CriarPedidoCommand(string DescricaoItem, Guid ClienteId) : ICommand<CriarPedidoResult>;

public record CriarPedidoResult(Guid Id, string CodigoRastreio);
