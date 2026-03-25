
using EventPlus.WebAPI.DTO;
using EventPlus.WebAPI.Interface;
using EventPlus.WebAPI.Interfaces;
using EventPlus.WebAPI.Models;
using EventPlus.WebAPI.Repositories;
using EventPlus.WebAPI.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EventPlus.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TipoUsuarioController : ControllerBase
{
    private ITipoUsuarioRepository _tipoUsuarioRepository;

    public TipoUsuarioController(ITipoUsuarioRepository tipoUsuarioRepository)
    {
        _tipoUsuarioRepository = tipoUsuarioRepository;
    }
    /// <summary>
    /// Endpoint da API que faz a chamada para o metodo da lista os tipos de Usuario
    /// </summary>
    /// <returns>status code 200 e a lista de tipos de Usuario</returns>
    [HttpGet]
    public IActionResult Listar()
    {
        try
        {
            return Ok(_tipoUsuarioRepository.Listar());
        }
        catch (Exception erro)
        {

            return BadRequest(erro.Message);
        }
    }
    /// <summary>
    /// Endpoin da API que faz a chamada para o método de busca de um tipo de Usuario especifico 
    /// </summary>
    /// <param name="id">Id do tipo de Usuario buscado</param>
    /// <returns>Status Code 200 e o tipo de Usuario</returns>
    [HttpGet("{id}")]
    public IActionResult BuscarPorIdUsuario(Guid id)
    {
        try
        {
            return Ok(_tipoUsuarioRepository.BuscarPorId(id));
        }
        catch (Exception erro)
        {

            return BadRequest(erro.Message);
        }
    }
    /// <summary>
    /// Endpoint da API que faz a chamada para  o método de atualizar um tipo de evento
    /// </summary>
    /// <param name="Id">Id do tipo evento a ser atualizado</param>
    /// <returns></returns>
    [HttpPut("{id}")]

    public IActionResult Atualizar(Guid Id, Models.TipoEvento tipoEvento)
    {
        try
        {
            var tipoUsuarioAtualizado = new Models.TipoEvento
            {
                Titulo = tipoEvento.Titulo!
            };
            _tipoUsuarioRepository.Atualizar(Id, tipoEvento);
            return StatusCode(204, tipoEvento);
        }
        catch (Exception erro)
        {

            return BadRequest(erro.Message);
        }
    }
    /// <summary>
    /// Endpoint da API que faz chamada para o método de cadastrar um tipo de Usuario
    /// </summary>
    /// <param name="tipoEvento">tipo de Usuario a ser cadastrado</param>
    /// <returns>Status code 201 e o tipo de Usuario  a ser cadastrado</returns>
    [HttpPost]
    public IActionResult Cadastrar(DTO.TipoEventoDTO tipoEvento)
    {
        try
        {
            var novoTipoUsuario = new TipoUsuario
            {
                Titulo = tipoEvento.Titulo!
            };

            _tipoUsuarioRepository.Cadastrar(novoTipoUsuario);

            return StatusCode(201, novoTipoUsuario);
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }

    /// <summary>
    /// Endpoint da api que faz a chamada para  o método  de deletar um tipo de Usuario
    /// </summary>
    /// <param name="id">Id do tipo do evento a ser excluído</param>
    /// <returns>Status  Code 204</returns>
    [HttpDelete("{id}")]

    public IActionResult Delete(Guid id)
    {
        try
        {
            _tipoUsuarioRepository.Deletar(id);

            return NoContent();
        }
        catch (Exception erro)
        {
            return BadRequest(erro.Message);
        }
    }
}