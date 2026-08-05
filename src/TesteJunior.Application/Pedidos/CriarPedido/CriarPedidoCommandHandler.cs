using TesteJunior.Application.Messaging;
using TesteJunior.Domain.Clientes;
using TesteJunior.Domain.Pedidos;
using TesteJunior.Domain.Shared;

namespace TesteJunior.Application.Pedidos.CriarPedido;

public class CriarPedidoCommandHandler : ICommandHandler<CriarPedidoCommand, CriarPedidoResult>
{
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IClienteRepository _clienteRepository;

    public CriarPedidoCommandHandler(IPedidoRepository pedidoRepository, IClienteRepository clienteRepository)
    {
        _pedidoRepository = pedidoRepository;
        _clienteRepository = clienteRepository;
    }

    public async Task<Result<CriarPedidoResult>> Handle(CriarPedidoCommand request, CancellationToken cancellationToken)
    {
        var clienteExiste = await _clienteRepository.ExisteAsync(request.ClienteId);

        if (!clienteExiste)
        {
            return Result.Failure<CriarPedidoResult>(
                Error.Create("ClienteId inválido", "O cliente informado não foi encontrado."));
        }

        var pedido = new Pedido
        {
            Id = Guid.NewGuid(),
            CodigoRastreio = $"PED-{Random.Shared.Next(100000, 999999)}",
            DescricaoItem = request.DescricaoItem,
            ClienteId = request.ClienteId
        };

        await _pedidoRepository.AdicionarAsync(pedido);

        return new CriarPedidoResult(pedido.Id, pedido.CodigoRastreio);
    }
}
