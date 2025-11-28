# BlackFriday Database

Este projeto contém a definição do banco de dados **BlackFriday**, usado para armazenar informações de produtos em promoção.

## 📂 Estrutura

- **Database:** `BlackFriday`
- **Tabela:** `Produto`

### Produto
| Coluna      | Tipo              | Descrição                          |
|-------------|-------------------|------------------------------------|
| Id          | UNIQUEIDENTIFIER  | Identificador único do produto      |
| Nome        | NVARCHAR(200)     | Nome do produto                     |
| Preco       | DECIMAL(18,2)     | Preço do produto (2 casas decimais) |
| Quantidade  | INT               | Quantidade disponível em estoque    |

## 🚀 Como usar

1. Execute o script SQL `create_blackfriday.sql` em seu servidor SQL Server.
2. O banco de dados `BlackFriday` será criado com a tabela `Produto`.
3. Insira produtos com comandos `INSERT` para popular a tabela.

