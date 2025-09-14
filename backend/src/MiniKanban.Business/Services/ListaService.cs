using MiniKanban.Business.Interfaces;
using MiniKanban.Business.Interfaces.Repositories;
using MiniKanban.Business.Interfaces.Services;
using MiniKanban.Business.Models;
using MiniKanban.Business.Models.Validations;

namespace MiniKanban.Business.Services
{
    public class ListaService : BaseService, IListaService
    {
        private readonly IListaRepository _listaRepository;

        public ListaService(INotificador notificador, IListaRepository listaRepository) : base(notificador)
        {
            _listaRepository = listaRepository;
        }

        public async Task Adicionar(Lista lista)
        {
            if (!(ExecutarValidacao(new ListaValidation(), lista) || !ExecutarValidacao(new QuadroValidation(), lista.Quadro)))
                return;

            if (_listaRepository.Buscar(x => x.Nome == lista.Nome).Result.Any())
            {
                Notificar("Já existe uma lista com o nome informado.");
                return;
            }

            await _listaRepository.Adicionar(lista);
        }

        public async Task Atualizar(Lista lista)
        {
            if (!(ExecutarValidacao(new ListaValidation(), lista) || !ExecutarValidacao(new QuadroValidation(), lista.Quadro)))
                return;

            await _listaRepository.Atualizar(lista);
        }

        public async Task Inativar(Lista lista)
        {
            lista.Inativar();

            await Atualizar(lista);
        }

        public async Task Remover(Guid id)
        {
            var lista = await _listaRepository.ObterListaComCartoes(id);

            if (lista == null)
            {
                Notificar("Essa lista não existe!");
                return;
            }

            if (lista.Cartoes != null && lista.Cartoes.Any())
            {
                Notificar("A lista possui cartões cadastrados!");
                return;
            }

            await _listaRepository.Remover(id);
        }

        public void Dispose()
        {
            _listaRepository?.Dispose();
        }
    }
}
