using MediatR;
using Totvs.Produtos.Application.DTOs;
using Totvs.Produtos.Domain.Entities;
using Totvs.Produtos.Domain.Repositories;

namespace Totvs.Produtos.Application.Handlers;

public class CriarProdutoHandler : IRequestHandler<CriarProdutoCommand, ProdutoDto>
{
	private readonly IProdutoRepository _repo;
	public CriarProdutoHandler(IProdutoRepository repo) => _repo = repo;

	public async Task<ProdutoDto> Handle(CriarProdutoCommand request, CancellationToken ct)
	{
		var produto = new Produto(Guid.NewGuid(), request.Nome, request.Preco, request.Quantidade);
		await _repo.AdicionarAsync(produto, ct);
		return new ProdutoDto(produto.Id, produto.Nome, produto.Preco, produto.Quantidade);
	}
}

public class AtualizarProdutoHandler : IRequestHandler<AtualizarProdutoCommand, ProdutoDto>
{
	private readonly IProdutoRepository _repo;
	public AtualizarProdutoHandler(IProdutoRepository repo) => _repo = repo;

	public async Task<ProdutoDto> Handle(AtualizarProdutoCommand request, CancellationToken ct)
	{
		var existente = await _repo.ObterPorIdAsync(request.Id, ct) ?? throw new KeyNotFoundException("Produto não encontrado.");
		existente = new Produto(existente.Id, request.Nome, request.Preco, request.Quantidade);
		await _repo.AtualizarAsync(existente, ct);
		return new ProdutoDto(existente.Id, existente.Nome, existente.Preco, existente.Quantidade);
	}
}

public class RemoverProdutoHandler : IRequestHandler<RemoverProdutoCommand>
{
	private readonly IProdutoRepository _repo;
	public RemoverProdutoHandler(IProdutoRepository repo) => _repo = repo;

	public async Task Handle(RemoverProdutoCommand request, CancellationToken ct)
	{
		var existente = await _repo.ObterPorIdAsync(request.Id, ct)
						?? throw new KeyNotFoundException("Produto não encontrado.");
		await _repo.RemoverAsync(existente, ct);
	}
}


public class ObterProdutoHandler : IRequestHandler<ObterProdutoQuery, ProdutoDto?>
{
	private readonly IProdutoRepository _repo;
	public ObterProdutoHandler(IProdutoRepository repo) => _repo = repo;

	public async Task<ProdutoDto?> Handle(ObterProdutoQuery request, CancellationToken ct)
	{
		var p = await _repo.ObterPorIdAsync(request.Id, ct);
		return p is null ? null : new ProdutoDto(p.Id, p.Nome, p.Preco, p.Quantidade);
	}
}

public class ListarProdutosHandler : IRequestHandler<ListarProdutosQuery, IEnumerable<ProdutoDto>>
{
	private readonly IProdutoRepository _repo;
	public ListarProdutosHandler(IProdutoRepository repo) => _repo = repo;

	public async Task<IEnumerable<ProdutoDto>> Handle(ListarProdutosQuery request, CancellationToken ct)
	{
		var lista = await _repo.ListarAsync(ct);
		return lista.Select(p => new ProdutoDto(p.Id, p.Nome, p.Preco, p.Quantidade));
	}
}
