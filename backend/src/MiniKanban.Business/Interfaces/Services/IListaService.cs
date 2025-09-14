using MiniKanban.Business.Models;

namespace MiniKanban.Business.Interfaces.Services
{
    public interface IListaService : IDisposable
    {
        Task Adicionar(Lista lista);
        Task Atualizar(Lista lista);
        Task Inativar(Lista lista);
        Task Remover(Guid id);
    }
}
