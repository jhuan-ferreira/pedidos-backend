using System;
using System.Net;
using System.Web.Http;
using PedidoApi.Aplicacao.Dtos;
using PedidoApi.Aplicacao.Servicos;

namespace PedidoApi.Controllers
{
    [RoutePrefix("api/pedidos")]
    public class PedidosController : ApiController
    {
        private readonly PedidoServico servico;

        public PedidosController()
        {
            servico = new PedidoServico();
        }

        [HttpGet]
        [Route("")]
        public IHttpActionResult Listar([FromUri] string status = null)
        {
            try
            {
                return Ok(servico.Listar(status));
            }
            catch (ArgumentException ex)
            {
                return Content(HttpStatusCode.BadRequest, new { mensagem = ex.Message });
            }
        }

        [HttpGet]
        [Route("{id:int}")]
        public IHttpActionResult ObterPorId(int id)
        {
            var pedido = servico.ObterPorId(id);
            return pedido == null ? (IHttpActionResult)NotFound() : Ok(pedido);
        }

        [HttpPost]
        [Route("")]
        public IHttpActionResult Criar(PedidoCriarDto dto)
        {
            try
            {
                var id = servico.Criar(dto);
                return Created("api/pedidos/" + id, new { id });
            }
            catch (ArgumentException ex)
            {
                return Content(HttpStatusCode.BadRequest, new { mensagem = ex.Message });
            }
        }

        [HttpPut]
        [Route("{id:int}/status")]
        public IHttpActionResult AtualizarStatus(int id, PedidoStatusDto dto)
        {
            try
            {
                return servico.AtualizarStatus(id, dto) ? (IHttpActionResult)Ok() : NotFound();
            }
            catch (ArgumentException ex)
            {
                return Content(HttpStatusCode.BadRequest, new { mensagem = ex.Message });
            }
        }

        [HttpDelete]
        [Route("{id:int}")]
        public IHttpActionResult Excluir(int id)
        {
            return servico.Excluir(id) ? (IHttpActionResult)Ok() : NotFound();
        }
    }
}
