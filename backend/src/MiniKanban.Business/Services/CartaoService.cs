using MiniKanban.Business.Interfaces;
using MiniKanban.Business.Interfaces.Repositories;
using MiniKanban.Business.Interfaces.Services;
using MiniKanban.Business.Models;
using MiniKanban.Business.Models.Validations;

namespace MiniKanban.Business.Services
{
    public class CartaoService : BaseService, ICartaoService
    {
        private readonly ICartaoRepository _cartaoRepository;

        public CartaoService(INotificador notificador, ICartaoRepository cartaoRepository) : base(notificador)
        {
            _cartaoRepository = cartaoRepository;
        }

        public async Task Adicionar(Cartao cartao)
        {
            if (!ExecutarValidacao(new CartaoValidation(), cartao) || !ExecutarValidacao(new ListaValidation(), cartao.Lista))
                return;

            await _cartaoRepository.Adicionar(cartao);
        }

        public async Task Atualizar(Cartao cartao)
        {
            if (!ExecutarValidacao(new CartaoValidation(), cartao) || !ExecutarValidacao(new ListaValidation(), cartao.Lista))
                return;

            await _cartaoRepository.Atualizar(cartao);
        }

        public async Task Inativar(Cartao cartao)
        {
            cartao.Inativar();
            await Atualizar(cartao);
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
