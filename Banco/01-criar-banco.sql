if db_id('PedidosTecnicoDb') is null
begin
    create database PedidosTecnicoDb;
end
go

use PedidosTecnicoDb;
go

if object_id('dbo.PedidoProdutos', 'U') is not null drop table dbo.PedidoProdutos;
if object_id('dbo.Pedidos', 'U') is not null drop table dbo.Pedidos;
if object_id('dbo.Produtos', 'U') is not null drop table dbo.Produtos;
go

create table dbo.Produtos
(
    Id int identity(1,1) not null primary key,
    Nome nvarchar(120) not null,
    Descricao nvarchar(500) null,
    Preco decimal(18,2) not null,
    Estoque int not null,
    Ativo bit not null constraint DF_Produtos_Ativo default 1,
    CriadoEm datetime2 not null constraint DF_Produtos_CriadoEm default sysdatetime(),
    constraint CK_Produtos_Preco check (Preco > 0),
    constraint CK_Produtos_Estoque check (Estoque >= 0)
);

create table dbo.Pedidos
(
    Id int identity(1,1) not null primary key,
    ClienteNome nvarchar(160) not null,
    Status int not null,
    Total decimal(18,2) not null,
    CriadoEm datetime2 not null constraint DF_Pedidos_CriadoEm default sysdatetime(),
    constraint CK_Pedidos_Status check (Status in (1, 2, 3)),
    constraint CK_Pedidos_Total check (Total >= 0)
);

create table dbo.PedidoProdutos
(
    PedidoId int not null,
    ProdutoId int not null,
    Quantidade int not null,
    PrecoUnitario decimal(18,2) not null,
    constraint PK_PedidoProdutos primary key (PedidoId, ProdutoId),
    constraint FK_PedidoProdutos_Pedidos foreign key (PedidoId) references dbo.Pedidos(Id),
    constraint FK_PedidoProdutos_Produtos foreign key (ProdutoId) references dbo.Produtos(Id),
    constraint CK_PedidoProdutos_Quantidade check (Quantidade > 0),
    constraint CK_PedidoProdutos_PrecoUnitario check (PrecoUnitario > 0)
);
go

insert into dbo.Produtos (Nome, Descricao, Preco, Estoque, Ativo) values
('Caderno Executivo', 'Caderno capa dura 96 folhas', 29.90, 40, 1),
('Caneta Azul', 'Caneta esferográfica azul', 3.50, 150, 1),
('Mochila Urbana', 'Mochila para notebook 15 polegadas', 189.90, 15, 1),
('Garrafa Térmica', 'Garrafa inox 500ml', 79.90, 25, 1);

insert into dbo.Pedidos (ClienteNome, Status, Total) values
('Maria Oliveira', 1, 36.90),
('Carlos Santos', 2, 269.80),
('Ana Costa', 3, 29.90);

insert into dbo.PedidoProdutos (PedidoId, ProdutoId, Quantidade, PrecoUnitario) values
(1, 1, 1, 29.90),
(1, 2, 2, 3.50),
(2, 3, 1, 189.90),
(2, 4, 1, 79.90),
(3, 1, 1, 29.90);
