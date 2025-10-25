using CQRSDapper.Features.Products.Commands;
using CQRSDapper.Features.Products.Queries;
using Microsoft.AspNetCore.Mvc;

namespace CQRSDapper.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public ProductsController(IMediator mediator) => _mediator = mediator;

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var items = await _mediator.Send(new GetProductsQuery());
            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var item = await _mediator.Send(new GetProductByIdQuery(id));
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateProductCommand cmd)
        {
            var id = await _mediator.Send(cmd);
            return CreatedAtAction(nameof(Get), new { id }, new { id });
        }

        
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateProductCommand cmd)
        {
            if (id != cmd.Id) return BadRequest();
            var affected = await _mediator.Send(cmd);
            if (affected == 0) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var affected = await _mediator.Send(new DeleteProductCommand(id));
            if (affected == 0) return NotFound();
            return NoContent();
        }
        
    }
}
