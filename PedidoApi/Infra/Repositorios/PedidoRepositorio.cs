using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;
using PedidoApi.Dominio.Entidades;
using PedidoApi.Dominio.Enums;
using PedidoApi.Infra.Dados;

namespace PedidoApi.Infra.Repositorios
{
    public class PedidoRepositorio
    {
        private readonly ConexaoBanco conexaoBanco;

        public PedidoRepositorio()
        {
            conexaoBanco = new ConexaoBanco();
        }

        public IEnumerable<Pedido> Listar(StatusPedido? status)
        {
            using (var conexao = conexaoBanco.Criar())
            {
                const string sql = @"select Id, ClienteNome, Status, Total, CriadoEm
                                     from Pedidos
                                     where (@Status is null or Status = @Status)
                                     order by CriadoEm desc";

                return conexao.Query<Pedido>(sql, new { Status = status.HasValue ? (int?)((int)status.Value) : null });
            }
        }

        public Pedido ObterPorId(int id)
        {
            using (var conexao = conexaoBanco.Criar())
            {
                var pedido = conexao.QueryFirstOrDefault<Pedido>(
                    "select Id, ClienteNome, Status, Total, CriadoEm from Pedidos where Id = @Id",
                    new { Id = id });

                if (pedido == null)
                {
                    return null;
                }

                pedido.Itens = conexao.Query<PedidoProduto>(
                    @"select pp.ProdutoId, p.Nome as ProdutoNome, pp.Quantidade, pp.PrecoUnitario,
                             pp.Quantidade * pp.PrecoUnitario as Subtotal
                      from PedidoProdutos pp
                      inner join Produtos p on p.Id = pp.ProdutoId
                      where pp.PedidoId = @Id
                      order by p.Nome",
                    new { Id = id }).ToList();

                return pedido;
            }
        }

        public int Inserir(Pedido pedido)
        {
            using (var conexao = conexaoBanco.Criar())
            {
                conexao.Open();

                using (var transacao = conexao.BeginTransaction())
                {
                    try
                    {
                        var pedidoId = conexao.ExecuteScalar<int>(
                            @"insert into Pedidos (ClienteNome, Status, Total)
                              values (@ClienteNome, @Status, @Total);
                              select cast(scope_identity() as int);",
                            new { pedido.ClienteNome, Status = (int)pedido.Status, pedido.Total },
                            transacao);

                        foreach (var item in pedido.Itens)
                        {
                            conexao.Execute(
                                @"insert into PedidoProdutos (PedidoId, ProdutoId, Quantidade, PrecoUnitario)
                                  values (@PedidoId, @ProdutoId, @Quantidade, @PrecoUnitario);
                                  update Produtos set Estoque = Estoque - @Quantidade where Id = @ProdutoId;",
                                new { PedidoId = pedidoId, item.ProdutoId, item.Quantidade, item.PrecoUnitario },
                                transacao);
                        }

                        transacao.Commit();
                        return pedidoId;
                    }
                    catch
                    {
                        transacao.Rollback();
                        throw;
                    }
                }
            }
        }

        public bool AtualizarStatus(int id, StatusPedido status)
        {
            using (var conexao = conexaoBanco.Criar())
            {
                return conexao.Execute(
                    "update Pedidos set Status = @Status where Id = @Id",
                    new { Id = id, Status = (int)status }) > 0;
            }
        }

        public bool Excluir(int id)
        {
            using (var conexao = conexaoBanco.Criar())
            {
                conexao.Open();

                using (var transacao = conexao.BeginTransaction())
                {
                    var pedido = conexao.QueryFirstOrDefault<Pedido>(
                        "select Id, Status from Pedidos where Id = @Id",
                        new { Id = id },
                        transacao);

                    if (pedido == null)
                    {
                        return false;
                    }

                    var itens = conexao.Query<PedidoProduto>(
                        "select ProdutoId, Quantidade from PedidoProdutos where PedidoId = @Id",
                        new { Id = id },
                        transacao);

                    foreach (var item in itens)
                    {
                        conexao.Execute(
                            "update Produtos set Estoque = Estoque + @Quantidade where Id = @ProdutoId",
                            item,
                            transacao);
                    }

                    conexao.Execute("delete from PedidoProdutos where PedidoId = @Id", new { Id = id }, transacao);
                    conexao.Execute("delete from Pedidos where Id = @Id", new { Id = id }, transacao);
                    transacao.Commit();
                    return true;
                }
            }
        }
    }
}
