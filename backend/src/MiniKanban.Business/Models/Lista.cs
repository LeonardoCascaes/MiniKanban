namespace MiniKanban.Business.Models
{
    public class Lista : Entity
    {
        public string? Nome { get; private set; }
        public int QuadroId { get; private set; }
        public Quadro? Quadro { get; private set; }
        public ICollection<Cartao>? Cartoes { get; private set; }
    }
}
