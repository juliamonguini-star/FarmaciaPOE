using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FarmaciaDomain.Base;

namespace FarmaciaDomain
{
    public class VendaItem : BaseEntity
    {
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
        public decimal Desconto { get; set; }
        public Lote LoteVendaItem { get; set; }
    }
}