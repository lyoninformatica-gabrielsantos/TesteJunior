using TesteJunior.Application.Messaging;

namespace TesteJunior.Application.Clientes.CriarCliente;

public record CriarClienteCommand(string Nome, string Cpf) : ICommand<Guid>;
