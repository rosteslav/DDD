using Demo.Application.Contracts;
using Demo.Application.Mediator;
using Demo.Domain.Enities;

namespace Demo.Application.Features.Items.Queries.GetAllItems;

public class GetAllItemsQueryHandler(IItemRepository itemRepository) : IRequestHandler<GetAllItemsQuery, IEnumerable<Item>>
{
    private readonly IItemRepository _itemRepository = itemRepository;

    public async Task<IEnumerable<Item>> Handle(GetAllItemsQuery request, CancellationToken cancellationToken = default)
        => await _itemRepository.Get();
}

