using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Totvs.Produtos.Domain.Entities;

namespace Totvs.Produtos.Domain.Repositories
{
	public interface IProdutoRepository
	{
		Task<IEnumerable<Produto>> ListarAsync(CancellationToken ct = default);
		Task<Produto?> ObterPorIdAsync(Guid id, CancellationToken ct = default);
		Task AdicionarAsync(Produto produto, CancellationToken ct = default);
		Task AtualizarAsync(Produto produto, CancellationToken ct = default);
		Task RemoverAsync(Produto produto, CancellationToken ct = default);
	}
}
