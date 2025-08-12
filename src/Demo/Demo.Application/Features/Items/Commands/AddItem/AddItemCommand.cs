using Demo.Application.Mediator;

namespace Demo.Application.Features.Items.Commands.AddItem;

public sealed record AddItemCommand(string Name) : IRequest<bool>;