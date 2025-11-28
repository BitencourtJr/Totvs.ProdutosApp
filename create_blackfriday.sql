-- Criar o banco de dados
CREATE DATABASE BlackFriday;
GO

-- Usar o banco recém-criado
USE BlackFriday;
GO

-- Criar a tabela Produto
CREATE TABLE Produto (
    Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    Nome NVARCHAR(200) NOT NULL,
    Preco DECIMAL(18,2) NOT NULL,
    Quantidade INT NOT NULL
);

-- Insert
USE BlackFriday;
GO

INSERT INTO Produto (Id, Nome, Preco, Quantidade) VALUES
(NEWID(), 'Geladeira Frost Free 450L', 3299.90, 15),
(NEWID(), 'Fogão 5 Bocas Inox', 1899.00, 20),
(NEWID(), 'Micro-ondas 32L', 599.99, 30),
(NEWID(), 'Máquina de Lavar 12kg', 2499.00, 12),
(NEWID(), 'Secadora de Roupas 10kg', 2199.00, 10),
(NEWID(), 'Aspirador de Pó Vertical', 499.90, 25),
(NEWID(), 'Liquidificador 1000W', 299.90, 40),
(NEWID(), 'Batedeira Planetária', 699.00, 18),
(NEWID(), 'Cafeteira Expresso Automática', 1299.00, 8),
(NEWID(), 'Sanduicheira Grill', 199.90, 35),
(NEWID(), 'Panela Elétrica de Arroz 5L', 249.90, 22),
(NEWID(), 'Air Fryer 5L', 599.00, 28),
(NEWID(), 'Ventilador de Coluna 50cm', 349.90, 30),
(NEWID(), 'Ar Condicionado Split 12000 BTUs', 2299.00, 14),
(NEWID(), 'Purificador de Água', 899.00, 16),
(NEWID(), 'Fritadeira Elétrica Industrial', 1599.00, 6),
(NEWID(), 'Torradeira Inox', 249.90, 20),
(NEWID(), 'Exaustor de Cozinha', 799.00, 12),
(NEWID(), 'Forno Elétrico 45L', 999.00, 10),
(NEWID(), 'Chaleira Elétrica Inox', 199.00, 25);