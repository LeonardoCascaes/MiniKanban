using MiniKanban.Business.Models;

namespace MiniKanban.Business.Interfaces.Repositories
{
    public interface IQuadroRepository : IRepository<Quadro>
    {
        Task<Quadro> ObterQuadroComListas(Guid id);
    }
}
