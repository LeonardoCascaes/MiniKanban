namespace MiniKanban.Business.Models
{
    public class Cartao : Entity
    {
        public string Titulo { get; private set; }
        public string Descricao { get; private set; }
        public bool Concluido { get; private set; } 
        public DateTime? DataConclusao { get; private set; }
        public Guid ListaId { get; private set; }
        public Lista? Lista { get; private set; }

        public Cartao(Guid id, string titulo, string? descricao, Guid listaId)
        {
            Id = id;
            Titulo = titulo;
            Descricao = descricao ?? string.Empty;
            ListaId = listaId;
        }

        public void Concluir()
        {
            Concluido = true;
            DataConclusao = DateTime.Now;
        }
    }
}
