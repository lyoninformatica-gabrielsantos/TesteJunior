using MediatR;
using TesteJunior.Application.Clientes.CriarCliente;
using TesteJunior.Application.Clientes.VerificarClienteExiste;

namespace TesteJunior.API.Endpoints;

public static class ClienteEndpoints
{
    public static IEndpointRouteBuilder MapClienteEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/clientes")
            .WithTags("Gerenciar Clientes");

        group.MapPost("/", async (CriarClienteCommand command, IMediator mediator) =>
        {
            var result = await mediator.Send(command);

            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(result.Error);
        })
        .WithName("CriarCliente")
        .WithDescription("Interface para cadastro de um novo cliente.");

        group.MapGet("/{id:guid}/existe", async (Guid id, IMediator mediator) =>
        {
            var result = await mediator.Send(new VerificarClienteExisteQuery(id));

            return result.IsSuccess
                ? Results.Ok(new { existe = result.Value })
                : Results.BadRequest(result.Error);
        })
        .WithName("VerificarClienteExiste")
        .WithDescription("Verifica se um cliente existe no banco de dados em memória.");

        return app;
    }
}
