using FarmaciaDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FarmaciaRepository.Mapping
{
    public class VendaMap : IEntityTypeConfiguration<Venda>
    {
        public void Configure(EntityTypeBuilder<Venda> builder)
        {
            builder.ToTable("Venda");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.DataVenda).HasColumnType("timestamp without time zone");
            builder.Property(x => x.Documento).HasMaxLength(20);
            builder.Property(x => x.FormaPagamento).HasMaxLength(50);
            builder.Property(x => x.ValorTotal).HasPrecision(10, 2);
            builder.HasMany(x => x.VendaItens).WithOne()
                .HasForeignKey("VendaId").IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}