using FarmaciaDomain;
using FluentValidation;

namespace FarmaciaService.Validator
{
    public class LoteValidator : AbstractValidator<Lote>
    {
        public LoteValidator()
        {
            RuleFor(x => x.NumeroLote)
                .NotEmpty()
                .WithMessage("Informe o número do lote.")
                .MaximumLength(50);

            RuleFor(x => x.DataValidade)
                .NotEmpty()
                .WithMessage("Informe a data de validade.");

            RuleFor(x => x.Quantidade)
                .GreaterThanOrEqualTo(0)
                .WithMessage("A quantidade não pode ser negativa.");

            RuleFor(x => x.PrecoUnitario)
                .GreaterThan(0)
                .WithMessage("O preço deve ser maior que zero.");

            RuleFor(x => x.FornecedorId)
                .GreaterThan(0)
                .WithMessage("Selecione um fornecedor.");

            RuleFor(x => x.MedicamentoId)
                .GreaterThan(0)
                .WithMessage("Selecione um medicamento.");
        }
    }
}