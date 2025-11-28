using MediatR;
using Microsoft.AspNetCore.Mvc;
using Totvs.Produtos.Application.DTOs;

namespace Produtos.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProdutosController : ControllerBase
{
	private readonly IMediator _mediator;
	public ProdutosController(IMediator mediator) => _mediator = mediator;

	[HttpGet]
	public async Task<ActionResult<IEnumerable<ProdutoDto>>> Get()
	{
		var produtos = await _mediator.Send(new ListarProdutosQuery());
		return Ok(produtos);
	}

	[HttpGet("{id:guid}")]
	public async Task<ActionResult<ProdutoDto>> GetById(Guid id)
	{
		var result = await _mediator.Send(new ObterProdutoQuery(id));
		return result is null ? NotFound() : Ok(result);
	}

	[HttpPost]
	public async Task<ActionResult<ProdutoDto>> Post([FromBody] CriarProdutoCommand cmd)
	{
		var created = await _mediator.Send(cmd);
		return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
	}

	[HttpPut("{id:guid}")]
	public async Task<ActionResult<ProdutoDto>> Put(Guid id, [FromBody] AtualizarProdutoCommand cmd)
	{
		if (id != cmd.Id) return BadRequest("Id do path difere do corpo.");
		var updated = await _mediator.Send(cmd);
		return Ok(updated);
	}

	[HttpDelete("{id:guid}")]
	public async Task<IActionResult> Delete(Guid id)
	{
		await _mediator.Send(new RemoverProdutoCommand(id));
		return NoContent();
	}
}