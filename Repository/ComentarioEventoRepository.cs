using EventPlus.WebAPI.BdContextEvent;
using EventPlus.WebAPI.Interfaces;
using EventPlus.WebAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace EventPlus.WebAPI.Repository;

public class ComentarioEventoRepository : IComentarioEventoRepository
{
    private readonly EventContext _Context;
    private object?[]? id;

    public ComentarioEventoRepository(EventContext context)
    {
        _Context = context;
    }

    public void Atualizar(Guid id, Presenca presenca)
    {
        throw new NotImplementedException();
    }


    public void Atualizar(Guid id, ComentarioEvento comentario)
    {
        throw new NotImplementedException();
    }

    public ComentarioEvento BuscarPorIdUsuario(Guid IdUsuario, Guid IdEvento)
    {
        return _Context.ComentarioEventos
            .Include(comentario => comentario.IdUsuarioNavigation)
            .FirstOrDefault(usuario => usuario.IdUsuario == IdUsuario)!;
    }

    public void Cadastrar(ComentarioEvento comentarioEvento)
    {
        _Context.ComentarioEventos.Add(comentarioEvento);
        _Context.SaveChanges();
    }

    public void Deletar(Guid IdComentarioEvento)
    {

        var ComentarioBuscando = _Context.ComentarioEventos.Find(id);
        if (ComentarioBuscando != null)
        {
            _Context.ComentarioEventos.Remove(ComentarioBuscando);
            _Context.SaveChanges();
        }
    }

    public List<ComentarioEvento> List(Guid IdEvento)
    {

        return _Context.ComentarioEventos
             .OrderBy(ComentarioEvento => ComentarioEvento.Sitacao)
             .ToList();
    }

    public List<ComentarioEvento> ListarSomenteExibe(Guid IdEvento)
    {
        return _Context.ComentarioEventos
               .OrderBy(comentarioEvento => comentarioEvento.Exibe)
               .OrderBy(comentarioEvento => comentarioEvento.DataComentarioEvento)
               .OrderBy(ComentarioEvento => ComentarioEvento.Descricao)
               .ToList();
    }
}