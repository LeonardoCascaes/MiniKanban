namespace MiniKanban.Business.Models
{
    public class Quadro : Entity
    {
        public string Nome { get; private set; }
        public ICollection<Lista>? Listas { get; private set; }

        public Quadro(string nome, ICollection<Lista>? listas)
        {
            Nome = nome;
            Listas = listas;
        }
    }
}
