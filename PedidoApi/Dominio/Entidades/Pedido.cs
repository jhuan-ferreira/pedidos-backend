using System;
using System.Collections.Generic;
using PedidoApi.Dominio.Enums;

namespace PedidoApi.Dominio.Entidades
{
    public class Pedido
    {
        public int Id { get; set; }
        public string ClienteNome { get; set; }
        public StatusPedido Status { get; set; }
        public decimal Total { get; set; }
        public DateTime CriadoEm { get; set; }
        public IList<PedidoProduto> Itens { get; set; }

        public Pedido()
        {
            Itens = new List<PedidoProduto>();
        }
    }
}
