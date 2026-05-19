using System;
using System.Net;
using System.Web.Http;
using PedidoApi.Aplicacao.Dtos;
using PedidoApi.Aplicacao.Servicos;

namespace PedidoApi.Controllers
{
    [RoutePrefix("api/produtos")]
    public class ProdutosController : ApiController
    {
        private readonly ProdutoServico servico;

        public ProdutosController()
        {
            servico = new ProdutoServico();
        }

        [HttpGet]
        [Route("")]
        public IHttpActionResult Listar()
        {
            return Ok(servico.Listar());
        }

        [HttpGet]
        [Route("{id:int}")]
        public IHttpActionResult ObterPorId(int id)
        {
            var produto = servico.ObterPorId(id);
            return produto == null ? (IHttpActionResult)NotFound() : Ok(produto);
        }

        [HttpPost]
        [Route("")]
        public IHttpActionResult Criar(ProdutoSalvarDto dto)
        {
            try
            {
                var id = servico.Criar(dto);
                return Created("api/produtos/" + id, new { id });
            }
            catch (ArgumentException ex)
            {
                return Content(HttpStatusCode.BadRequest, new { mensagem = ex.Message });
            }
        }

        [HttpPut]
        [Route("{id:int}")]
        public IHttpActionResult Atualizar(int id, ProdutoSalvarDto dto)
        {
            try
            {
                return servico.Atualizar(id, dto) ? (IHttpActionResult)Ok() : NotFound();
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
