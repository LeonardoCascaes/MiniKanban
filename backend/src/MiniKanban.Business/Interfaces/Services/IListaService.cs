using MiniKanban.Business.Models;

namespace MiniKanban.Business.Interfaces.Services
{
    public interface IListaService : IDisposable
    {
        Task Adicionar(Lista cartao);
        Task Atualizar(Lista cartao);
        Task Remover(Guid id);
    }
}
