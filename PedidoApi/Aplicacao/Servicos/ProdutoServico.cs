using System;
using System.Collections.Generic;
using System.Linq;
using PedidoApi.Aplicacao.Dtos;
using PedidoApi.Dominio.Entidades;
using PedidoApi.Infra.Repositorios;

namespace PedidoApi.Aplicacao.Servicos
{
    public class ProdutoServico
    {
        private readonly ProdutoRepositorio repositorio;

        public ProdutoServico()
        {
            repositorio = new ProdutoRepositorio();
        }

        public IEnumerable<ProdutoDto> Listar()
        {
            return repositorio.Listar().Select(ParaDto);
        }

        public ProdutoDto ObterPorId(int id)
        {
            var produto = repositorio.ObterPorId(id);
            return produto == null ? null : ParaDto(produto);
        }

        public int Criar(ProdutoSalvarDto dto)
        {
            Validar(dto);

            return repositorio.Inserir(new Produto
            {
                Nome = dto.Nome.Trim(),
                Descricao = dto.Descricao,
                Preco = dto.Preco,
                Estoque = dto.Estoque,
                Ativo = dto.Ativo
            });
        }

        public bool Atualizar(int id, ProdutoSalvarDto dto)
        {
            Validar(dto);

            return repositorio.Atualizar(new Produto
            {
                Id = id,
                Nome = dto.Nome.Trim(),
                Descricao = dto.Descricao,
                Preco = dto.Preco,
                Estoque = dto.Estoque,
                Ativo = dto.Ativo
            });
        }

        public bool Excluir(int id)
        {
            return repositorio.Excluir(id);
        }

        private static void Validar(ProdutoSalvarDto dto)
        {
            if (dto == null)
            {
                throw new ArgumentException("Informe os dados do produto.");
            }

            if (string.IsNullOrWhiteSpace(dto.Nome))
            {
                throw new ArgumentException("Informe o nome do produto.");
            }

            if (dto.Preco <= 0)
            {
                throw new ArgumentException("O preço deve ser maior que zero.");
            }

            if (dto.Estoque < 0)
            {
                throw new ArgumentException("O estoque não pode ser negativo.");
            }
        }

        private static ProdutoDto ParaDto(Produto produto)
        {
            return new ProdutoDto
            {
                Id = produto.Id,
                Nome = produto.Nome,
                Descricao = produto.Descricao,
                Preco = produto.Preco,
                Estoque = produto.Estoque,
                Ativo = produto.Ativo
            };
        }
    }
}
