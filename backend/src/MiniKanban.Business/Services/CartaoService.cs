using MiniKanban.Business.Interfaces.Repositories;
using MiniKanban.Business.Interfaces.Services;
using MiniKanban.Business.Models;

namespace MiniKanban.Business.Services
{
    public class CartaoService : BaseService, ICartaoService
    {
        private readonly ICartaoRepository _cartaoRepository;

        public CartaoService(ICartaoRepository cartaoRepository)
        {
            _cartaoRepository = cartaoRepository;
        }

        public async Task Adicionar(Cartao cartao)
        {
            await _cartaoRepository.Adicionar(cartao);
            await _cartaoRepository.SaveChanges();
        }

        public async Task Atualizar(Cartao cartao)
        {
            await _cartaoRepository.Atualizar(cartao);
        }

        public async Task Remover(Guid id)
        {
            await _cartaoRepository.Remover(id);
        }

        public void Dispose()
        {
            _cartaoRepository?.Dispose();
        }
    }
}
