using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MiniKanban.Business.Models;

namespace MiniKanban.Data.Mappings
{
    public class QuadroMapping : IEntityTypeConfiguration<Quadro>
    {
        public void Configure(EntityTypeBuilder<Quadro> builder)
        {
            builder.ToTable("Quadros");
            builder.HasKey(q => q.Id);

            builder.Property(q => q.Nome)
                .IsRequired()
                .HasColumnType("varchar(20)");

            builder.HasMany(q => q.Listas)
                .WithOne(l => l.Quadro)
                .HasForeignKey(l => l.QuadroId);
        }
    }
}
