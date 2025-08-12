using MediatR;

namespace Demo.Application.Features.Items.Commands.AddItem;

public sealed record AddItemCommand(string Name) : IRequest;
