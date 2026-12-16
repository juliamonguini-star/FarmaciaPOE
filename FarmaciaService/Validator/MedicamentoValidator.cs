using FarmaciaDomain;
using FluentValidation;

namespace FarmaciaService.Validator
{
    public class MedicamentoValidator : AbstractValidator<Medicamento>
    {
        public MedicamentoValidator()
        {
            RuleFor(x => x.NomeMed)
                .NotEmpty()
                .WithMessage("Informe o nome do medicamento.")
                .MaximumLength(150);

            RuleFor(x => x.PrincipioAtivo)
                .NotEmpty()
                .WithMessage("Informe o princípio ativo.")
                .MaximumLength(150);

            RuleFor(x => x.TipoVenda)
                .NotEmpty()
                .WithMessage("Informe o tipo de venda.")
                .MaximumLength(50);

            RuleFor(x => x.CategoriaId)
                .GreaterThan(0)
                .WithMessage("Selecione uma categoria.");
        }
    }
}