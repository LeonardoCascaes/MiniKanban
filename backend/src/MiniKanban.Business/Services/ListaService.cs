using MiniKanban.Business.Interfaces.Repositories;
using MiniKanban.Business.Interfaces.Services;
using MiniKanban.Business.Models;

namespace MiniKanban.Business.Services
{
    public class ListaService : BaseService, IListaService
    {
        private readonly IListaRepository _listaRepository;

        public ListaService(IListaRepository listaRepository)
        {
            _listaRepository = listaRepository;
        }

        public async Task Adicionar(Lista lista)
        {
            await _listaRepository.Adicionar(lista);
            await _listaRepository.SaveChanges();
        }

        public async Task Atualizar(Lista lista)
        {
            await _listaRepository.Atualizar(lista);
        }

        public async Task Remover(Guid id)
        {
            await _listaRepository.Remover(id);
        }

        public void Dispose()
        {
            _listaRepository?.Dispose();
        }
    }
}
