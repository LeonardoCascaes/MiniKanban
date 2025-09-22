using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MiniKanban.Business.Models;

namespace MiniKanban.Data.Mappings
{
    public class CartaoMapping : IEntityTypeConfiguration<Cartao>
    {
        public void Configure(EntityTypeBuilder<Cartao> builder)
        {
            builder.ToTable("Cartoes");
            builder.HasKey(c => c.Id);

            builder.Property(c => c.Titulo)
                .IsRequired()
                .HasColumnType("varchar(30)");

            builder.Property(c => c.Descricao)
                .HasColumnType("varchar(300)");


            builder.HasOne(c => c.Lista)
                .WithMany(l => l.Cartoes)
                .HasForeignKey(c => c.ListaId);
        }
    }
}
