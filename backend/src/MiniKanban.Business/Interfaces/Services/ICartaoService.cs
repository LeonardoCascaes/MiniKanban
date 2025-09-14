using MiniKanban.Business.Models;

namespace MiniKanban.Business.Interfaces.Services
{
    public interface ICartaoService : IDisposable
    {
        Task Adicionar(Cartao cartao);
        Task Atualizar(Cartao cartao);
        Task Inativar(Cartao cartao);
        Task Remover(Guid id);
    }
}
