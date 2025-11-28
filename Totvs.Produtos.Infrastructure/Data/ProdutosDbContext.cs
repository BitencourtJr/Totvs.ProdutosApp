
using Microsoft.EntityFrameworkCore;
using Totvs.Produtos.Domain.Entities;

namespace Totvs.Produtos.Infrastructure.Data
{
	public class ProdutosDbContext : DbContext
	{
		public ProdutosDbContext(DbContextOptions<ProdutosDbContext> options) : base(options) { }

		public DbSet<Produto> Produtos => Set<Produto>();

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<Produto>(e =>
			{
				e.HasKey(p => p.Id);
				e.Property(p => p.Nome).IsRequired().HasMaxLength(200);
				e.Property(p => p.Preco).HasPrecision(18, 2);
				e.Property(p => p.Quantidade);
			});
		}
	}
}
