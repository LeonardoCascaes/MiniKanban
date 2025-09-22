using MiniKanban.Business.Interfaces;
using MiniKanban.Business.Interfaces.Repositories;
using MiniKanban.Business.Interfaces.Services;
using MiniKanban.Business.Models;
using MiniKanban.Business.Models.Validations;

namespace MiniKanban.Business.Services
{
    public class QuadroService : BaseService, IQuadroService
    {
        private readonly IQuadroRepository _quadroRepository;

        public QuadroService(INotificador notificador, IQuadroRepository quadroRepository) : base(notificador)
        {
            _quadroRepository = quadroRepository;
        }

        public async Task Adicionar(Quadro quadro)
        {
            if (!ExecutarValidacao(new QuadroValidation(), quadro))
                return;

            if (_quadroRepository.Buscar(x => x.Nome == quadro.Nome).Result.Any())
            {
                Notificar("Já existe um quadro com o nome informado.");
                return;
            }

            await _quadroRepository.Adicionar(quadro);
        }

        public async Task Atualizar(Quadro quadro)
        {
            if (!ExecutarValidacao(new QuadroValidation(), quadro))
                return;

            await _quadroRepository.Atualizar(quadro);
        }

        public async Task Inativar(Quadro quadro)
        {
            quadro.Inativar();

            await Atualizar(quadro);
        }

        public async Task Remover(Guid id)
        {
            var quadro = await _quadroRepository.ObterQuadroComListas(id);

            if (quadro == null)
            {
                Notificar("Esse quadro não existe!");
                return;
            }

            if (quadro.Listas != null && quadro.Listas.Any())
            {
                Notificar("O quadro possui listas cadastradas!");
                return;
            }


            await _quadroRepository.Remover(id);
        }

        public void Dispose()
        {
            _quadroRepository?.Dispose();
        }
    }
}
