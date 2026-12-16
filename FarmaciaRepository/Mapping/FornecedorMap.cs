using FarmaciaDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FarmaciaRepository.Mapping
{
    public class FornecedorMap : IEntityTypeConfiguration<Fornecedor>
    {
        public void Configure(EntityTypeBuilder<Fornecedor> builder)
        {
            builder.ToTable("Fornecedor");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Cnpj).IsRequired().HasMaxLength(18);
            builder.Property(x => x.RazaoSocial).IsRequired().HasMaxLength(150);
            builder.Property(x => x.Telefone).HasMaxLength(20);
        }
    }
}