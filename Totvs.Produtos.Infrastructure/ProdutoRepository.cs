using Totvs.Produtos.Domain.Repositories;
using Totvs.Produtos.Infrastructure.Data;
using Totvs.Produtos.Domain.Entities;
using Microsoft.EntityFrameworkCore;


namespace Produtos.Infrastructure.Repositories;

public class ProdutoRepository : IProdutoRepository
{
	private readonly ProdutosDbContext _db;
	public ProdutoRepository(ProdutosDbContext db) => _db = db;

	public async Task<IEnumerable<Produto>> ListarAsync(CancellationToken ct = default) =>
		await _db.Produtos.AsNoTracking().ToListAsync(ct);

	public Task<Produto?> ObterPorIdAsync(Guid id, CancellationToken ct = default) =>
		_db.Produtos.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, ct);

	public async Task AdicionarAsync(Produto produto, CancellationToken ct = default)
	{
		await _db.Produtos.AddAsync(produto, ct);
		await _db.SaveChangesAsync(ct);
	}

	public async Task AtualizarAsync(Produto produto, CancellationToken ct = default)
	{
		_db.Produtos.Update(produto);
		await _db.SaveChangesAsync(ct);
	}

	public async Task RemoverAsync(Produto produto, CancellationToken ct = default)
	{
		_db.Produtos.Remove(produto);
		await _db.SaveChangesAsync(ct);
	}
}
