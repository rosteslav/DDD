using MediatR;

namespace Demo.Application.Features.Items.Commands.DeleteItem;

public sealed record DeleteItemCommand(int Id) : IRequest;
