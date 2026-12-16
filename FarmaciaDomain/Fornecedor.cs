using FarmaciaDomain.Base;

namespace FarmaciaDomain
{
    public class Fornecedor : BaseEntity
    {
        public string Cnpj { get; set; } = string.Empty;
        public string RazaoSocial { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        

       
    }
}