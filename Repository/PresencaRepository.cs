using EventPlus.WebAPI.BdContextEvent;
using EventPlus.WebAPI.Interfaces;
using EventPlus.WebAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace EventPlus.WebAPI.Repository;

public class PresencaRepository : IPresencaRepository
{
    private readonly EventContext _Context;

    public PresencaRepository(EventContext context)
    {
        _Context = context; 
    }

    /// <summary>
    /// Metodo que alterna a situacao da presenca 
    /// </summary>
    /// <param name="id">Id da presenca a ser alterado</param>
    public void Atualizar(Guid id)
    {
        var presencaBuscada = _Context.Presencas.Find(id);
        if (presencaBuscada != null)
        {
            presencaBuscada.Situacao = !presencaBuscada.Situacao;
            _Context.SaveChanges();
        }
    }
/// <summary>
/// Metodo que busca uma presenca por id 
/// </summary>
/// <param name="id">id da presenca a ser buscado </param>
/// <returns>presenca buscada</returns>
    public Presenca BuscarPorId(Guid id)
    {
        return _Context.Presencas
            .Include(p => p.IdEventoNavigation)
            .ThenInclude(e => e!.IdInstituicaoNavigation)
            .FirstOrDefault(p => p.IdPresenca == id)!;
    }

    public void Deletar(Guid id)
    {
        var presencaBuscada = _Context.Presencas.Find(id);
            if(presencaBuscada != null)
        {
            _Context.Presencas .Remove(presencaBuscada);
            _Context.SaveChanges();
        }
    }

    public void Inscrever(Presenca presenca)
    {
        _Context.Presencas.Add(presenca);
        _Context.SaveChanges();
    }

    public List<Presenca> Listar()
    {
        return _Context.Presencas
             .OrderBy(presenca => presenca.Situacao)
             .ToList();
    }


    /// <summary>
    /// Metodo que lista as presencas de um usuario em especifico 
    /// </summary>
    /// <param name="IdUsuario">id usuario para filtragem </param>
    /// <returns>lista de presencas de um usuario</returns>
    public List<Presenca> ListarMinhas(Guid IdUsuario)
    {
         return _Context.Presencas
            .Include (p => p.IdEventoNavigation)
            .ThenInclude(e => e!.IdInstituicaoNavigation)
            .Where(p => p.IdUsuario == IdUsuario)
            .ToList();
    }
}
