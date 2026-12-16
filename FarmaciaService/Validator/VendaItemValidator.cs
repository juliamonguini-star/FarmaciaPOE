using FarmaciaDomain;
using FluentValidation;

namespace FarmaciaService.Validator
{
    public class VendaItemValidator : AbstractValidator<VendaItem>
    {
        public VendaItemValidator()
        {
            RuleFor(x => x.Quantidade)
                .GreaterThan(0)
                .WithMessage("A quantidade deve ser maior que zero.");

            RuleFor(x => x.PrecoUnitario)
                .GreaterThan(0)
                .WithMessage("O preço deve ser maior que zero.");

            RuleFor(x => x.Desconto)
                .GreaterThanOrEqualTo(0)
                .WithMessage("O desconto não pode ser negativo.")
                .LessThanOrEqualTo(x => x.PrecoUnitario * x.Quantidade)
                .WithMessage("O desconto não pode superar o valor do item.");

            RuleFor(x => x.LoteVendaItem)
                .NotNull()
                .WithMessage("Selecione um lote.");
        }
    }
}