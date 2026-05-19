using System.Collections.Generic;

namespace PedidoApi.Aplicacao.Dtos
{
    public class PedidoResumoDto
    {
        public int Id { get; set; }
        public string ClienteNome { get; set; }
        public string Status { get; set; }
        public decimal Total { get; set; }
        public string CriadoEm { get; set; }
    }

    public class PedidoDetalheDto : PedidoResumoDto
    {
        public IList<PedidoItemDto> Itens { get; set; }
    }

    public class PedidoItemDto
    {
        public int ProdutoId { get; set; }
        public string ProdutoNome { get; set; }
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
        public decimal Subtotal { get; set; }
    }

    public class PedidoCriarDto
    {
        public string ClienteNome { get; set; }
        public IList<PedidoItemCriarDto> Itens { get; set; }
    }

    public class PedidoItemCriarDto
    {
        public int ProdutoId { get; set; }
        public int Quantidade { get; set; }
    }

    public class PedidoStatusDto
    {
        public string Status { get; set; }
    }
}
