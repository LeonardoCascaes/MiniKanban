namespace MiniKanban.Business.Models
{
    public class Cartao : Entity
    {
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public int ListaId { get; set; }
        public Lista Lista { get; set; }

        public Cartao(string titulo, string descricao, int listaId, Lista lista)
        {
            Titulo = titulo;
            Descricao = descricao;
            ListaId = listaId;
            Lista = lista;
        }
    }
}
