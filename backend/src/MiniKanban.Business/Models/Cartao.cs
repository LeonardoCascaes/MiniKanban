namespace MiniKanban.Business.Models
{
    public class Cartao : Entity
    {
        public string Titulo { get; private set; }
        public string Descricao { get; private set; }
        public bool Concluido { get; private set; } 
        public DateTime? DataConclusao { get; private set; }
        public int ListaId { get; private set; }
        public Lista Lista { get; private set; }

        public Cartao(Guid id, string titulo, string? descricao, int listaId, Lista lista)
        {
            Id = id;
            Titulo = titulo;
            Descricao = descricao ?? string.Empty;
            ListaId = listaId;
            Lista = lista;
        }

        public void Concluir()
        {
            Concluido = true;
            DataConclusao = DateTime.Now;
        }
    }
}
