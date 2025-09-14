namespace MiniKanban.Business.Models
{
    public class Lista : Entity
    {
        public string Nome { get; private set; }
        public int QuadroId { get; private set; }
        public Quadro Quadro { get; private set; }
        public ICollection<Cartao>? Cartoes { get; private set; }

        public Lista(Guid id, string nome, int quadroId, Quadro quadro, ICollection<Cartao>? cartoes)
        {
            Id = id;
            Nome = nome;
            QuadroId = quadroId;
            Quadro = quadro;
            Cartoes = cartoes;
        }
    }
}
