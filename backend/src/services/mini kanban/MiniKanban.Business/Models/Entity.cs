namespace MiniKanban.Business.Models
{
    public abstract class Entity
    {
        public Guid Id { get; protected set; }
        public DateTime DataInclusao { get; protected set; }
        public DateTime? DataAlteracao { get; protected set; }
        public bool Ativo { get; protected set; } = true;
        public DateTime? DataInativacao { get; protected set; }

        protected Entity() { }

        protected Entity(Guid id) { Id = id; }

        public void Inativar()
        {
            Ativo = false;
            DataInativacao = DateTime.Now;
        }

        public void FoiAlterado()
        {
            DataAlteracao = DateTime.Now;
        }
    }
}
