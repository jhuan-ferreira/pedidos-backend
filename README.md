# Backend - PedidoApi

Desenvolvido em .NET Framework 4.8 C#. API REST para cadastro de produtos e acompanhamento de pedidos,

Além de ter utilizado ASP.NET WEB API, 
DAPPER
SQL SERVER

## Estrutura

- `PedidoApi/Controllers`: camada de apresentação da API.
- `PedidoApi/Aplicacao`: DTOs e regras de negócio.
- `PedidoApi/Dominio`: entidades e enums.
- `PedidoApi/Infra`: conexão com banco e repositórios Dapper.
- `Banco/01-criar-banco.sql`: criação do banco e carga inicial.

## Pré-requisitos

- Visual Studio com suporte a .NET Framework 4.8.
- SQL Server.

## Banco de dados

1. Devemos abrir o SQL Server
2. Executar o script onde podemos encontra-lo no diretório `Banco/01-criar-banco.sql`.
3. Ajustar a string de conexão em `PedidoApi/Web.config`.


## Como executar

1. Executar `PedidoSistema.sln` no Visual Studio.
2. Recompilar a solução e se precisar também devemos restaurar os pacotes NuGet.
3. Caso seja necessário precisamos definir `PedidoApi` como projeto inicial.
4. Rodar com IIS Express.
5. Por fim, Podemos acessar `http://localhost:5000/swagger`.

## Endpoints

- `GET /api/produtos`
- `GET /api/produtos/{id}`
- `POST /api/produtos`
- `PUT /api/produtos/{id}`
- `DELETE /api/produtos/{id}`
- `GET /api/pedidos?status=Aberto`
- `GET /api/pedidos/{id}`
- `POST /api/pedidos`
- `PUT /api/pedidos/{id}/status`
- `DELETE /api/pedidos/{id}`
