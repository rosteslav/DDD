using Demo.Application.Mediator;
using Demo.Domain.Enities;

namespace Demo.Application.Features.Items.Queries.GetAllItems;

public sealed record GetAllItemsQuery : IRequest<IEnumerable<Item>>;
