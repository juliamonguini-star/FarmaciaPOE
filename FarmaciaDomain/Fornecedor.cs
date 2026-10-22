using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FarmaciaDomain.Base;

namespace FarmaciaDomain
{
    public class Fornecedor : BaseEntity
    {
        public string RazaoSocial { get; set; }
        public string Cnpj { get; set; }
        public string Telefone { get; set; }
    }
}