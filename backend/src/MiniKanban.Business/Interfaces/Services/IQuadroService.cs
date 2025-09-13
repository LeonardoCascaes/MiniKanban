using MiniKanban.Business.Models;

namespace MiniKanban.Business.Interfaces.Services
{
    public interface IQuadroService : IDisposable
    {
        Task Adicionar(Quadro cartao);
        Task Atualizar(Quadro cartao);
        Task Remover(Guid id);
    }
}
