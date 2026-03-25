using EventPlus.WebAPI.DTO;
using EventPlus.WebAPI.Interfaces;
using EventPlus.WebAPI.Models;
using EventPlus.WebAPI.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EventPlus.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventoController : ControllerBase
    {
        private IEventoRepository _eventoRepository;

        public EventoController(IEventoRepository eventoRepository)
        {
            _eventoRepository = eventoRepository;
        }
        /// <summary>
        /// Endpoint da api que faz a chamada para o metodo de listar eventos filtrado por usuario
        /// </summary>
        /// <param name="idUsuario">Id do usuario para filtragem</param>
        /// <returns>lista  de eventoss filtrados por usuario</returns>
        [HttpGet("Usuario/{idUsuario}")]
        public IActionResult ListarPorId(Guid idUsuario)
        {
            try
            {
                return Ok(_eventoRepository.ListarPorId(idUsuario));
            }
            catch (Exception erro)
            {

                return BadRequest(erro.Message);
            }
        }
        /// <summary>
        /// Endpoint da API que faz a chamada para metodo de listar os proximos eventos
        /// </summary>
        /// <returns> status code 200 e uma lista de proximos eventos</returns>
        [HttpGet("listarProximos")]
        public IActionResult BuscarProximo()
        {
            try
            {
                return Ok(_eventoRepository.ListarProximos());
            }
            catch (Exception e)
            {

                return BadRequest(e.Message);
            }
        }
        /// <summary>
        /// Endpoint da API que faz chamada para o método de cadastrar um evento
        /// </summary>
        /// <param name="evento">um evento a ser cadastrado</param>
        /// <returns>Status code 201 e o tipo de evento a ser cadastrado</returns>
        [HttpPost]
        public IActionResult Cadastrar(Evento evento)
        {
            try
            {
                var novoEvento = new Evento
                {
                    Nome = evento.Nome!,
                    Descricao = evento.Descricao!,
                    DataEvento = evento.DataEvento!
                };

                return StatusCode(201, novoEvento);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        /// <summary>
        /// Endpoint da API que faz a chamada para  o método de atualizar um evento
        /// </summary>
        /// <param name="Id">Id do evento a ser atualizado</param>
        /// <param name="evento">um evento a ser atualizado</param>
        /// <returns></returns>
        [HttpPut]

        public IActionResult Atualizar(Guid Id, Evento evento)
        {
            try
            {
                var EventoAtualizado = new Evento
                {
                    Nome = evento.Nome!,
                    Descricao = evento.Descricao!,
                    DataEvento = evento.DataEvento!
                };
                _eventoRepository.Atualizar(Id, evento);
                return StatusCode(204, evento);
            }
            catch (Exception erro)
            {

                return BadRequest(erro.Message);
            }
        }
        /// <summary>
        /// Endpoint da api que faz a chamada para  o método  de deletar um evento 
        /// </summary>
        /// <param name="id">Id do evento a ser excluído</param>
        /// <returns>Status code 204</returns>
        [HttpDelete]

        public IActionResult Delete(Guid id)

        {
            try
            {
                _eventoRepository.Deletar(id);
                return NoContent();

            }
            catch (Exception erro)
            {

                return BadRequest(erro.Message);
            }
        }
    }
}
