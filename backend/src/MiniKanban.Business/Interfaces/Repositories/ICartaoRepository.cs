using MiniKanban.Business.Models;

namespace MiniKanban.Business.Interfaces.Repositories
{
    public interface ICartaoRepository : IRepository<Cartao>
    {
        Task<IEnumerable<Cartao>> ObterCartoesPorLista(Guid listaId);

    }
}
