using FarmaciaDomain;
using FluentValidation;

namespace FarmaciaService.Validator
{
    public class VendaValidator : AbstractValidator<Venda>
    {
        public VendaValidator()
        {
            RuleFor(x => x.DataVenda)
                .NotEmpty()
                .WithMessage("Informe a data da venda.");

            RuleFor(x => x.Documento)
                .MaximumLength(20);

            RuleFor(x => x.FormaPagamento)
                .NotEmpty()
                .WithMessage("Informe a forma de pagamento.")
                .MaximumLength(50);

            RuleFor(x => x.ValorTotal)
                .GreaterThanOrEqualTo(0)
                .WithMessage("O valor total não pode ser negativo.");

            RuleFor(x => x.VendaItens)
                .NotEmpty()
                .WithMessage("Adicione pelo menos um item à venda.");

            RuleForEach(x => x.VendaItens)
                .SetValidator(new VendaItemValidator());
        }
    }
}