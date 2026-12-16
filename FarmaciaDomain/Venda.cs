using System;
using System.Collections.Generic;
using FarmaciaDomain.Base;

namespace FarmaciaDomain
{
    public class Venda : BaseEntity
    {
        public DateTime DataVenda { get; set; }
        public string Documento { get; set; } = string.Empty;
        public string FormaPagamento { get; set; } = string.Empty;
        public decimal ValorTotal { get; set; }
        public List<VendaItem> VendaItens { get; set; } = new List<VendaItem>();
    }
}