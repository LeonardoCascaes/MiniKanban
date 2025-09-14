namespace MiniKanban.Business.Models
{
    public class Quadro : Entity
    {
        public string Nome { get; private set; }
        public ICollection<Lista>? Listas { get; private set; }

        public Quadro(Guid id, string nome)
        {
            Id = id;
            Nome = nome;
        }
    }
}
