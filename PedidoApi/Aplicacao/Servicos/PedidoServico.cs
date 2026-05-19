using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using PedidoApi.Aplicacao.Dtos;
using PedidoApi.Dominio.Entidades;
using PedidoApi.Dominio.Enums;
using PedidoApi.Infra.Repositorios;

namespace PedidoApi.Aplicacao.Servicos
{
    public class PedidoServico
    {
        private readonly PedidoRepositorio pedidoRepositorio;
        private readonly ProdutoRepositorio produtoRepositorio;

        public PedidoServico()
        {
            pedidoRepositorio = new PedidoRepositorio();
            produtoRepositorio = new ProdutoRepositorio();
        }

        public IEnumerable<PedidoResumoDto> Listar(string status)
        {
            var statusPedido = ConverterStatusOpcional(status);
            return pedidoRepositorio.Listar(statusPedido).Select(ParaResumoDto);
        }

        public PedidoDetalheDto ObterPorId(int id)
        {
            var pedido = pedidoRepositorio.ObterPorId(id);
            return pedido == null ? null : ParaDetalheDto(pedido);
        }

        public int Criar(PedidoCriarDto dto)
        {
            ValidarCriacao(dto);

            var itensAgrupados = dto.Itens
                .GroupBy(x => x.ProdutoId)
                .Select(x => new PedidoItemCriarDto { ProdutoId = x.Key, Quantidade = x.Sum(i => i.Quantidade) })
                .ToList();

            var produtos = produtoRepositorio.ObterPorIds(itensAgrupados.Select(x => x.ProdutoId));
            var pedido = new Pedido
            {
                ClienteNome = dto.ClienteNome.Trim(),
                Status = StatusPedido.Aberto
            };

            foreach (var itemDto in itensAgrupados)
            {
                var produto = produtos.FirstOrDefault(x => x.Id == itemDto.ProdutoId);

                if (produto == null || !produto.Ativo)
                {
                    throw new ArgumentException("Produto inválido ou inativo: " + itemDto.ProdutoId);
                }

                if (produto.Estoque < itemDto.Quantidade)
                {
                    throw new ArgumentException("Estoque insuficiente para o produto: " + produto.Nome);
                }

                pedido.Itens.Add(new PedidoProduto
                {
                    ProdutoId = produto.Id,
                    ProdutoNome = produto.Nome,
                    Quantidade = itemDto.Quantidade,
                    PrecoUnitario = produto.Preco,
                    Subtotal = produto.Preco * itemDto.Quantidade
                });
            }

            pedido.Total = pedido.Itens.Sum(x => x.Subtotal);
            return pedidoRepositorio.Inserir(pedido);
        }

        public bool AtualizarStatus(int id, PedidoStatusDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Status))
            {
                throw new ArgumentException("Informe o status do pedido.");
            }

            var status = ConverterStatus(dto.Status);
            var pedido = pedidoRepositorio.ObterPorId(id);

            if (pedido == null)
            {
                return false;
            }

            if (pedido.Status == StatusPedido.Cancelado)
            {
                throw new ArgumentException("Pedido cancelado não pode mudar de status.");
            }

            return pedidoRepositorio.AtualizarStatus(id, status);
        }

        public bool Excluir(int id)
        {
            return pedidoRepositorio.Excluir(id);
        }

        private static void ValidarCriacao(PedidoCriarDto dto)
        {
            if (dto == null)
            {
                throw new ArgumentException("Informe os dados do pedido.");
            }

            if (string.IsNullOrWhiteSpace(dto.ClienteNome))
            {
                throw new ArgumentException("Informe o nome do cliente.");
            }

            if (dto.Itens == null || !dto.Itens.Any())
            {
                throw new ArgumentException("Informe ao menos um item para o pedido.");
            }

            if (dto.Itens.Any(x => x.Quantidade <= 0))
            {
                throw new ArgumentException("A quantidade dos itens deve ser maior que zero.");
            }
        }

        private static StatusPedido? ConverterStatusOpcional(string status)
        {
            if (string.IsNullOrWhiteSpace(status))
            {
                return null;
            }

            return ConverterStatus(status);
        }

        private static StatusPedido ConverterStatus(string status)
        {
            StatusPedido statusPedido;

            if (!Enum.TryParse(status, true, out statusPedido))
            {
                throw new ArgumentException("Status inválido. Use Aberto, Confirmado ou Cancelado.");
            }

            return statusPedido;
        }

        private static PedidoResumoDto ParaResumoDto(Pedido pedido)
        {
            return new PedidoResumoDto
            {
                Id = pedido.Id,
                ClienteNome = pedido.ClienteNome,
                Status = pedido.Status.ToString(),
                Total = pedido.Total,
                CriadoEm = pedido.CriadoEm.ToString("dd/MM/yyyy HH:mm", CultureInfo.GetCultureInfo("pt-BR"))
            };
        }

        private static PedidoDetalheDto ParaDetalheDto(Pedido pedido)
        {
            return new PedidoDetalheDto
            {
                Id = pedido.Id,
                ClienteNome = pedido.ClienteNome,
                Status = pedido.Status.ToString(),
                Total = pedido.Total,
                CriadoEm = pedido.CriadoEm.ToString("dd/MM/yyyy HH:mm", CultureInfo.GetCultureInfo("pt-BR")),
                Itens = pedido.Itens.Select(x => new PedidoItemDto
                {
                    ProdutoId = x.ProdutoId,
                    ProdutoNome = x.ProdutoNome,
                    Quantidade = x.Quantidade,
                    PrecoUnitario = x.PrecoUnitario,
                    Subtotal = x.Subtotal
                }).ToList()
            };
        }
    }
}
