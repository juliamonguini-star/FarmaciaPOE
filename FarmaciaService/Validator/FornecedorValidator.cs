using FarmaciaDomain;
using FluentValidation;

namespace FarmaciaService.Validator
{
    public class FornecedorValidator : AbstractValidator<Fornecedor>
    {
        public FornecedorValidator()
        {
            RuleFor(x => x.Cnpj)
                .NotEmpty()
                .WithMessage("Informe o CNPJ.")
                .MaximumLength(18);

            RuleFor(x => x.RazaoSocial)
                .NotEmpty()
                .WithMessage("Informe a razão social.")
                .MaximumLength(150);

            RuleFor(x => x.Telefone)
                .NotEmpty()
                .WithMessage("Informe o telefone.")
                .MaximumLength(20);
        }
    }
}