using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MiniKanban.Business.Models;

namespace MiniKanban.Data.Mappings
{
    public class ListaMapping : IEntityTypeConfiguration<Lista>
    {
        public void Configure(EntityTypeBuilder<Lista> builder)
        {
            builder.ToTable("Listas");
            builder.HasKey(l => l.Id);

            builder.Property(l => l.Nome)
                .IsRequired()
                .HasColumnType("varchar(20)");

            builder.HasOne(l => l.Quadro)
                .WithMany(q => q.Listas)
                .HasForeignKey(l => l.Quadro.Id);

            builder.HasMany(l => l.Cartoes)
                .WithOne(c => c.Lista)
                .HasForeignKey(c => c.ListaId);
        }
    }
}
