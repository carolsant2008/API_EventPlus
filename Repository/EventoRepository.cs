using EventPlus.WebAPI.BdContextEvent;
using EventPlus.WebAPI.Interfaces;
using EventPlus.WebAPI.Models;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Reflection.Metadata.Ecma335;

namespace EventPlus.WebAPI.Repository;

public class EventoRepository : IEventoRepository
{
    private readonly EventContext _Context;
   
    public EventoRepository(EventContext context)
    {
        _Context = context;
    }
    public object?[]? Id { get; set; } 
    public void Atualizar(Guid id, Evento evento)
    {
        var EventoBuscado = _Context.Eventos.Find(id);
        if (EventoBuscado != null)
        {
            EventoBuscado.Nome = evento.Nome;
            EventoBuscado.DataEvento = evento.DataEvento;
            EventoBuscado.Descricao = evento.Descricao;
            _Context.SaveChanges();
        }
    }

    public Evento BuscadoPorId(Guid id)
    {
        return _Context.Eventos.Find(id)!;
    }

    public void Cadastrar(Evento evento)
    {
       _Context.Eventos.Add(evento);
        _Context.SaveChanges();
    }

    public void Deletar(Guid id)
    {
        var EventoBuscado = _Context.Eventos.Find(id);
        if (EventoBuscado != null)
        { 
                _Context.Eventos.Remove(EventoBuscado);
                _Context.SaveChanges();
            }
    }

    /// <summary>
    /// Metodo que lista eventos filtrados pelas presenscas de um usuario
    /// </summary>
    /// <parem name="IdUsuario">Id de ususario para filtragem</parem>
    /// <returns>Listar eventos por usuario</returns>
    public List<Evento> ListarPorId(Guid IdUsuario)
    {
        return _Context.Eventos
            .Include(e => e.IdTipoEventoNavigation)
            .Include(e => e.IdInstituicaoNavigation)
            .Where(e => e.Presencas.Any(p => p.IdUsuario == IdUsuario && p.Situacao == true)).ToList();
    }
    /// <summary>
    /// Metodo que busca os proximos eventos que irao acontecer 
    /// </summary>
    /// <returns>Retorna uma lista de proximos eventos</returns>
    public List<Evento> ListarProximos()
    {
       return _Context.Eventos
             .Include(e => e.IdTipoEventoNavigation)
            .Include(e => e.IdInstituicaoNavigation)
            .Where(e => e.DataEvento >= DateTime.Now)
            .OrderBy(e => e.DataEvento)
            .ToList();
    }
}
