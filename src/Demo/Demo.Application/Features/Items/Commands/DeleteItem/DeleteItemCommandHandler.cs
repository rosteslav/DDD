using Demo.Application.Contracts;
using Demo.Application.Mediator;

namespace Demo.Application.Features.Items.Commands.DeleteItem;

public class DeleteItemCommandHandler(IItemRepository repository) : IRequestHandler<DeleteItemCommand, bool>
{
    private readonly IItemRepository _repository = repository;

    public async Task<bool> Handle(DeleteItemCommand request, CancellationToken cancellationToken = default)
    {
        await _repository.Delete(request.Id);
        return true;
    }
}
