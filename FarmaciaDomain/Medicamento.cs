using FarmaciaDomain.Base;

namespace FarmaciaDomain
{
    public class Medicamento : BaseEntity
    {
        public string NomeMed { get; set; } = string.Empty;

        public string PrincipioAtivo { get; set; } = string.Empty;

        public bool RequerReceita { get; set; }

        public string TipoVenda { get; set; } = string.Empty;

        public int CategoriaId { get; set; }

        public Categoria CategoriaMed { get; set; } = null!;
    }
}