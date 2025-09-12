using FluentValidation;

namespace MiniKanban.Business.Models.Validations
{
    public class QuadroValidation : AbstractValidator<Quadro>
    {
        public QuadroValidation()
        {
            RuleFor(c => c.Nome)
                .NotEmpty().WithMessage("O campo {PropertyName} precisa ser fornecido")
                .Length(2, 20).WithMessage("O campo {PropertyName} precisa ter entre {MinLength} e {MaxLength} caracteres");
        }
    }
}
