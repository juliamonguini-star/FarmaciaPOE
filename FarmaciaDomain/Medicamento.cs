using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FarmaciaDomain.Base;

namespace FarmaciaDomain
{
    public class Medicamento : BaseEntity
    {
        public string NomeMed { get; set; }
        public string PrincipioAtivo { get; set; }
        public string TipoVenda { get; set; }
        public bool RequerReceita { get; set; }
        public Categoria CategoriaMed { get; set; }
    }
}