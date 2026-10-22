using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FarmaciaDomain.Base;

namespace FarmaciaDomain
{
    public class Venda : BaseEntity
    {
        public DateTime DataVenda { get; set; }
        public string Documento { get; set; }
        public string FormaPagamento { get; set; }
        public decimal ValorTotal { get; set; }
        public List<VendaItem> VendaItens { get; set; }
    }
}