using Demo.Domain.Enities;
using MediatR;

namespace Demo.Application.Features.Items.Queries.GetAllItems;

public sealed record GetAllItemsQuery : IRequest<IEnumerable<Item>>;
