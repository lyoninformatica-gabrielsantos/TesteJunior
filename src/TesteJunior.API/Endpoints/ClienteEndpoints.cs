using MediatR;
using TesteJunior.Application.Clientes.CriarCliente;

namespace TesteJunior.API.Endpoints;

public static class ClienteEndpoints
{
    public static IEndpointRouteBuilder MapClienteEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/clientes")
            .WithTags("Clientes");

        group.MapPost("/", async (CriarClienteCommand command, IMediator mediator) =>
        {
            var result = await mediator.Send(command);

            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(result.Error);
        })
        .WithName("CriarCliente")
        .WithDescription("Cadastra um novo cliente.");

        return app;
    }
}
