using EventPlus.WebAPI.BdContextEvent;
using EventPlus.WebAPI.DTO;
using EventPlus.WebAPI.Interfaces;
using EventPlus.WebAPI.Models;

namespace EventPlus.WebAPI.Repository;

public class TipoEventoRepository : ITipoEventoRepository
{
    private readonly EventContext _context;

    public TipoEventoRepository (EventContext context)
    {
        _context = context;
    } 

    /// <summary>
    /// Atualiza um tipo de evento usando o rastreamento automatico
    /// </summary>
    /// <param name="id">id do tipo evento a ser atualizado</param>
    /// <param name="tipoEvento">Novos dados do tipo evento</param>
    public void Atualizar(Guid id, TipoEvento tipoEvento)
    {
         var tipoEventoBuscado = _context.TipoEvento.Find(id);
        if (tipoEventoBuscado != null)
        {
            tipoEventoBuscado.Titulo = tipoEvento.Titulo;
            _context.SaveChanges();
        }

    }


    /// <summary>
    /// Busca um tipo de evento por id 
    /// </summary>
    /// <param name="id">id do tipo evento a ser buscado</param>
    /// <returns>Objeto do tipoEvento com as informacoes do tipo de evento buscado</returns>
    public TipoEvento BuscarPorId(Guid id)
    {
        return _context.TipoEvento.Find(id)!;
    }
    /// <summary>
    /// Cadastra um novo tipo de evento 
    /// </summary>
    /// <param name="tipoEvento">Tipo de evento de ser cadastrado</param>
    public void Cadastrar(TipoEvento tipoEvento)
    {
        _context.TipoEvento.Add(tipoEvento);
        _context.SaveChanges();
    }

    /// <summary>
    /// Deleta um tipo de evento
    /// </summary>
    /// <param name="id">id do tipo evento a ser deletado</param>
    public void Deletar(Guid id)
    {
        var tipoEventoBuscado = _context.TipoEvento.Find(id);
        if (tipoEventoBuscado != null)
        {
            _context.TipoEvento.Remove(tipoEventoBuscado);
            _context.SaveChanges();
        }
    }

    /// <summary>
    /// Busca a lista de tipo de eventos cadastrado 
    /// </summary>
    /// <returns>Uma lista de tipo eventos</returns>
    public List<TipoEvento> Listar()
    {
      return _context.TipoEvento.OrderBy(tipoEvento => tipoEvento.Titulo).ToList();
    }
}
