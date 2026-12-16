using FarmaciaDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FarmaciaRepository.Mapping
{
    public class LoteMap : IEntityTypeConfiguration<Lote>
    {
        public void Configure(EntityTypeBuilder<Lote> builder)
        {
            builder.ToTable("Lote");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.NumeroLote)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.DataValidade)
                .HasColumnType("date");

            builder.Property(x => x.PrecoUnitario)
                .HasPrecision(10, 2);

            builder.HasOne(x => x.FornecedorLote)
                .WithMany()
                .HasForeignKey(x => x.FornecedorId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.MedicamentoLote)
                .WithMany()
                .HasForeignKey(x => x.MedicamentoId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}