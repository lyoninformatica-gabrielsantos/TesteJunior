using TesteJunior.Application.Messaging;
using TesteJunior.Domain.Clientes;
using TesteJunior.Domain.Shared;

namespace TesteJunior.Application.Clientes.VerificarClienteExiste;

public class VerificarClienteExisteQueryHandler : IQueryHandler<VerificarClienteExisteQuery, bool>
{
    private readonly IClienteRepository _clienteRepository;

    public VerificarClienteExisteQueryHandler(IClienteRepository clienteRepository)
    {
        _clienteRepository = clienteRepository;
    }

    public async Task<Result<bool>> Handle(VerificarClienteExisteQuery request, CancellationToken cancellationToken)
    {
        var existe = await _clienteRepository.ExisteAsync(request.ClienteId);

        return existe;
    }
}
