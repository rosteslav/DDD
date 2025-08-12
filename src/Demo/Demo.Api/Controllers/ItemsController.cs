using Demo.Application.Features.Items.Commands.AddItem;
using Demo.Application.Features.Items.Commands.DeleteItem;
using Demo.Application.Features.Items.Queries.GetAllItems;
using Demo.Application.Mediator;
using Demo.Domain.Enities;
using Microsoft.AspNetCore.Mvc;

namespace BuildingMarket.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ItemsController(Mediator mediator, ILogger<ItemsController> logger) : ControllerBase
    {
        Mediator _mediator = mediator;
        private readonly ILogger<ItemsController> _logger = logger;

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Item>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Get(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetAllItemsQuery(), cancellationToken);
            _logger.LogInformation($"Items are: {string.Join(", ", result.Select(x => x.Name).ToArray())}");
            return Ok(result);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<IActionResult> Add([FromBody] AddItemCommand addItemCommand, CancellationToken cancellationToken)
        {
            _ = await _mediator.Send(addItemCommand, cancellationToken);
            _logger.LogInformation($"New Item: {addItemCommand.Name}");
            return Created();
        }

        [HttpDelete]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Delete([FromQuery] int id, CancellationToken cancellationToken)
        {
            var command = new DeleteItemCommand(id);
            _ = await _mediator.Send(command, cancellationToken);
            _logger.LogInformation($"Delete Itme with id: {id}");
            return NoContent();
        }
    }
}