using Demo.Application.Contracts;
using Demo.Application.Mediator;
using Demo.Domain.Enities;

namespace Demo.Application.Features.Items.Commands.AddItem;

public class AddItemCommandHandler(IItemRepository itemRepository) : IRequestHandler<AddItemCommand, bool>
{
    private readonly IItemRepository _itemRepository = itemRepository;

    public async Task<bool> Handle(AddItemCommand request, CancellationToken cancellationToken = default)
    {
        var item = new Item(request.Name);
        await _itemRepository.Add(item);
        return true;
    }
}
