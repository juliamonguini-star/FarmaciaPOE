
using FarmaciaDomain.Base;

namespace FarmaciaDomain
{
    public class Lote : BaseEntity
    {
        public string NumeroLote { get; set; } = string.Empty;
        public DateTime DataValidade { get; set; }
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
        public Fornecedor FornecedorLote { get; set; } = null!;
        public Medicamento MedicamentoLote { get; set; } = null!;
        public int MedicamentoId { get; set; }

        public int FornecedorId { get; set; }
    }
}