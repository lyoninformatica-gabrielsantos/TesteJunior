using MediatR;
using TesteJunior.Application.Pedidos.CriarPedido;

namespace TesteJunior.API.Endpoints;

public static class PedidoEndpoints
{
    public static IEndpointRouteBuilder MapPedidoEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/pedidos")
            .WithTags("Gerenciar Pedidos");

        group.MapPost("/", async (CriarPedidoCommand command, IMediator mediator) =>
        {
            var result = await mediator.Send(command);

            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(result.Error);
        })
        .WithName("CriarPedido")
        .WithDescription("Interface para criação de um novo pedido.");

        return app;
    }
}
