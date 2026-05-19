using System.Collections.Generic;
using System.Linq;
using Dapper;
using PedidoApi.Dominio.Entidades;
using PedidoApi.Infra.Dados;

namespace PedidoApi.Infra.Repositorios
{
    public class ProdutoRepositorio
    {
        private readonly ConexaoBanco conexaoBanco;

        public ProdutoRepositorio()
        {
            conexaoBanco = new ConexaoBanco();
        }

        public IEnumerable<Produto> Listar()
        {
            using (var conexao = conexaoBanco.Criar())
            {
                return conexao.Query<Produto>("select Id, Nome, Descricao, Preco, Estoque, Ativo, CriadoEm from Produtos order by Nome");
            }
        }

        public Produto ObterPorId(int id)
        {
            using (var conexao = conexaoBanco.Criar())
            {
                return conexao.QueryFirstOrDefault<Produto>(
                    "select Id, Nome, Descricao, Preco, Estoque, Ativo, CriadoEm from Produtos where Id = @Id",
                    new { Id = id });
            }
        }

        public int Inserir(Produto produto)
        {
            using (var conexao = conexaoBanco.Criar())
            {
                return conexao.ExecuteScalar<int>(
                    @"insert into Produtos (Nome, Descricao, Preco, Estoque, Ativo)
                      values (@Nome, @Descricao, @Preco, @Estoque, @Ativo);
                      select cast(scope_identity() as int);",
                    produto);
            }
        }

        public bool Atualizar(Produto produto)
        {
            using (var conexao = conexaoBanco.Criar())
            {
                var linhas = conexao.Execute(
                    @"update Produtos
                      set Nome = @Nome, Descricao = @Descricao, Preco = @Preco, Estoque = @Estoque, Ativo = @Ativo
                      where Id = @Id",
                    produto);

                return linhas > 0;
            }
        }

        public bool Excluir(int id)
        {
            using (var conexao = conexaoBanco.Criar())
            {
                var usadoEmPedido = conexao.ExecuteScalar<int>(
                    "select count(1) from PedidoProdutos where ProdutoId = @Id",
                    new { Id = id });

                if (usadoEmPedido > 0)
                {
                    return conexao.Execute("update Produtos set Ativo = 0 where Id = @Id", new { Id = id }) > 0;
                }

                return conexao.Execute("delete from Produtos where Id = @Id", new { Id = id }) > 0;
            }
        }

        public IList<Produto> ObterPorIds(IEnumerable<int> ids)
        {
            using (var conexao = conexaoBanco.Criar())
            {
                return conexao.Query<Produto>(
                    "select Id, Nome, Descricao, Preco, Estoque, Ativo, CriadoEm from Produtos where Id in @Ids",
                    new { Ids = ids.ToArray() }).ToList();
            }
        }
    }
}
