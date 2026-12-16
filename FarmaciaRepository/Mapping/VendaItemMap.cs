using FarmaciaDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FarmaciaRepository.Mapping
{
    public class VendaItemMap : IEntityTypeConfiguration<VendaItem>
    {
        public void Configure(EntityTypeBuilder<VendaItem> builder)
        {
            builder.ToTable("VendaItem");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.PrecoUnitario).HasPrecision(10, 2);
            builder.Property(x => x.Desconto).HasPrecision(10, 2);
            builder.HasOne(x => x.LoteVendaItem).WithMany()
                .HasForeignKey("LoteId").IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}