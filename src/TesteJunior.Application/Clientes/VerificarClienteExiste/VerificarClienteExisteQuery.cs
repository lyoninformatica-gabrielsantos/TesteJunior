using TesteJunior.Application.Messaging;

namespace TesteJunior.Application.Clientes.VerificarClienteExiste;

public record VerificarClienteExisteQuery(Guid ClienteId) : IQuery<bool>;
