namespace Totvs.Produtos.Application.DTOs;

public record ProdutoDto(Guid Id, string Nome, decimal Preco, int Quantidade);
public record CriarProdutoCommand(string Nome, decimal Preco, int Quantidade) : MediatR.IRequest<ProdutoDto>;
public record AtualizarProdutoCommand(Guid Id, string Nome, decimal Preco, int Quantidade) : MediatR.IRequest<ProdutoDto>;
public record RemoverProdutoCommand(Guid Id) : MediatR.IRequest;
public record ObterProdutoQuery(Guid Id) : MediatR.IRequest<ProdutoDto?>;
public record ListarProdutosQuery() : MediatR.IRequest<IEnumerable<ProdutoDto>>;