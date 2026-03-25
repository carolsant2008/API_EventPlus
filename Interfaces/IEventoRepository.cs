using EventPlus.WebAPI.Models;

namespace EventPlus.WebAPI.Interfaces;

public interface IEventoRepository
{
    void Atualizar(Guid id, Evento evento);
    void Cadastrar(Evento evento);
    void Deletar (Guid id);
    Evento BuscadoPorId (Guid id);  
    List<Evento> ListarPorId (Guid idUsuario);
    List<Evento> ListarProximos();
}
