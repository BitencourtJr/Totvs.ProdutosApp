using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Totvs.Produtos.Domain.Entities
{
	public class Produto
	{
		public Guid Id { get;  set; }
		public string Nome { get;  set; }
		public decimal Preco { get;  set; }
		public int Quantidade { get;  set; }

		private Produto() { } // EF

		public Produto(Guid id, string nome, decimal preco, int quantidade)
		{
			if (string.IsNullOrWhiteSpace(nome)) throw new ArgumentException("Nome é obrigatório.");
			if (preco < 0) throw new ArgumentException("Preço não pode ser negativo.");
			if (quantidade < 0) throw new ArgumentException("Quantidade não pode ser negativa.");

			Id = id == Guid.Empty ? Guid.NewGuid() : id;
			Nome = nome.Trim();
			Preco = preco;
			Quantidade = quantidade;
		}

		public void Atualizar(string nome, decimal preco, int quantidade)
		{
			if (string.IsNullOrWhiteSpace(nome)) throw new ArgumentException("Nome é obrigatório.");
			if (preco < 0) throw new ArgumentException("Preço não pode ser negativo.");
			if (quantidade < 0) throw new ArgumentException("Quantidade não pode ser negativa.");

			Nome = nome.Trim();
			Preco = preco;
			Quantidade = quantidade;
		}
	}
}
