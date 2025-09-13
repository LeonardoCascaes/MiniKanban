using MiniKanban.Business.Interfaces.Repositories;
using MiniKanban.Business.Interfaces.Services;
using MiniKanban.Business.Models;

namespace MiniKanban.Business.Services
{
    public class QuadroService : BaseService, IQuadroService
    {
        private readonly IQuadroRepository _quadroRepository;

        public QuadroService(IQuadroRepository quadroRepository)
        {
            _quadroRepository = quadroRepository;
        }

        public async Task Adicionar(Quadro cartao)
        {
            await _quadroRepository.Adicionar(cartao);
        }

        public async Task Atualizar(Quadro cartao)
        {
            await _quadroRepository.Atualizar(cartao);
        }

        public async Task Remover(Guid id)
        {
            await _quadroRepository.Remover(id);
        }

        public void Dispose()
        {
            _quadroRepository?.Dispose();
        }
    }
}
