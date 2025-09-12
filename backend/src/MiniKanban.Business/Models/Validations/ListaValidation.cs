using FluentValidation;

namespace MiniKanban.Business.Models.Validations
{
    public class ListaValidation : AbstractValidator<Lista>
    {
        public ListaValidation()
        {
            RuleFor(c => c.Nome)
                .NotEmpty().WithMessage("O campo {PropertyName} precisa ser fornecido")
                .Length(2, 20).WithMessage("O campo {PropertyName} precisa ter entre {MinLength} e {MaxLength} caracteres");

            RuleFor(c => c.QuadroId)
               .GreaterThan(0).WithMessage("A lista precisa estar associado a um quadro válido");
        }
    }
}
