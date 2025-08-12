using Demo.Application.Mediator;

namespace Demo.Application.Features.Items.Commands.DeleteItem;

public sealed record DeleteItemCommand(int Id) : IRequest<bool>;
