using Demo.Application.Features.Items.Commands.AddItem;
using Demo.Application.Features.Items.Commands.DeleteItem;
using Demo.Application.Features.Items.Queries.GetAllItems;
using Demo.Application.Mediator;
using Demo.Domain.Enities;
using Microsoft.Extensions.DependencyInjection;

namespace Demo.Application;

public static class ApplicationServiceRegistration
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddSingleton<Mediator.Mediator>();
        services.AddTransient<IRequestHandler<AddItemCommand, bool>, AddItemCommandHandler>();
        services.AddTransient<IRequestHandler<DeleteItemCommand, bool>, DeleteItemCommandHandler>();
        services.AddTransient<IRequestHandler<GetAllItemsQuery, IEnumerable<Item>>, GetAllItemsQueryHandler>();

        return services;
    }
}
