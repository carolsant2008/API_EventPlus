using EventPlus.WebAPI.Models;

namespace EventPlus.WebAPI.Interface;

public interface ITipoUsuarioRepository
{
    void Cadastrar(TipoUsuario tipoUsuario);
    void Deletar(Guid id);
    List<TipoUsuario> Listar();
    TipoUsuario BuscarPorId(Guid id);
    void Atualizar(Guid id, TipoUsuario tipoUsuario);
    void Atualizar(Guid id, TipoEvento tipoEvento);
}
