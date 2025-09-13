using MiniKanban.Business.Models;

namespace MiniKanban.Business.Interfaces.Repositories
{
    public interface IListaRepository : IRepository<Lista>
    {
        Task<IEnumerable<Lista>> ObterListasPorQuadro(Guid quadroId);
        Task<Lista> ObterListaComCartoes(Guid id);
    }
}
