using FarmaciaDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FarmaciaRepository.Mapping
{
    public class MedicamentoMap : IEntityTypeConfiguration<Medicamento>
    {
        public void Configure(EntityTypeBuilder<Medicamento> builder)
        {
            builder.ToTable("Medicamento");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.NomeMed).IsRequired().HasMaxLength(150);
            builder.Property(x => x.PrincipioAtivo).HasMaxLength(150);
            builder.Property(x => x.TipoVenda).HasMaxLength(50);
            builder.HasOne(x => x.CategoriaMed).WithMany()
.HasForeignKey(x => x.CategoriaId).IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}