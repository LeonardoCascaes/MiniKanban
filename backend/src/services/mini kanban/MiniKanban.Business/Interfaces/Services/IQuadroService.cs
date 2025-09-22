using MiniKanban.Business.Models;

namespace MiniKanban.Business.Interfaces.Services
{
    public interface IQuadroService : IDisposable
    {
        Task Adicionar(Quadro quadro);
        Task Atualizar(Quadro quadro);
        Task Inativar(Quadro quadro);
        Task Remover(Guid id);
    }
}
