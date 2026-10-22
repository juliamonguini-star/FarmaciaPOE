using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FarmaciaDomain.Base;

namespace FarmaciaDomain
{
    public class Lote : BaseEntity
    {
        public string NumeroLote { get; set; }
        public DateTime DataValidade { get; set; }
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
        public Medicamento MedicamentoLote { get; set; }
        public Fornecedor FornecedorLote { get; set; }
    }
}