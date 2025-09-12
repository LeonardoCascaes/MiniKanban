using FluentValidation;

namespace MiniKanban.Business.Models.Validations
{
    public class CartaoValidation : AbstractValidator<Cartao>
    {
        public CartaoValidation()
        {
            RuleFor(c => c.Titulo)
                .NotEmpty().WithMessage("O campo {PropertyName} precisa ser fornecido")
                .Length(2, 30).WithMessage("O campo {PropertyName} precisa ter entre {MinLength} e {MaxLength} caracteres");

            RuleFor(c => c.Descricao)
                .NotEmpty().WithMessage("O campo {PropertyName} precisa ser fornecido")
                .Length(2, 300).WithMessage("O campo {PropertyName} precisa ter entre {MinLength} e {MaxLength} caracteres");

            RuleFor(c => c.ListaId)
                .GreaterThan(0).WithMessage("O cartão precisa estar associado a uma lista válida");
        }
    }
}
