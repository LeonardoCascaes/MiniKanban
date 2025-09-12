namespace MiniKanban.Business.Models
{
    public class Cartao : Entity
    {
        public string? Titulo { get; set; }
        public string? Descricao { get; set; }
        public int ListaId { get; set; }
        public Lista? Lista { get; set; }
    }
}
