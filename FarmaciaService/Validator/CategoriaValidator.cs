using FarmaciaDomain;
using FluentValidation;

namespace FarmaciaService.Validator
{
    public class CategoriaValidator : AbstractValidator<Categoria>
    {
        public CategoriaValidator()
        {
            RuleFor(x => x.NomeCat)
                .NotEmpty()
                .WithMessage("Informe o nome da categoria.")
                .MaximumLength(100)
                .WithMessage("O nome deve ter até 100 caracteres.");
        }
    }
}