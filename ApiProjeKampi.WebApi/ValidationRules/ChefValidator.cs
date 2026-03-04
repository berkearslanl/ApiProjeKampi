using ApiProjeKampi.WebApi.Entities;
using FluentValidation;

namespace ApiProjeKampi.WebApi.ValidationRules
{
    public class ChefValidator : AbstractValidator<Chef>
    {
        public ChefValidator()
        {
            RuleFor(x => x.NameSurname)
                .NotEmpty().WithMessage("Şef adı soyadı boş bırakılamaz.")
                .MinimumLength(3).WithMessage("Şef adı soyadı en az 3 karakter olmalıdır.")
                .MaximumLength(100).WithMessage("Şef adı soyadı en fazla 100 karakter olabilir.");

            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Şef unvanı boş bırakılamaz.")
                .MaximumLength(100).WithMessage("Şef unvanı en fazla 100 karakter olabilir.");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Açıklama boş bırakılamaz.")
                .MinimumLength(10).WithMessage("Açıklama en az 10 karakter olmalıdır.")
                .MaximumLength(1000).WithMessage("Açıklama en fazla 1000 karakter olabilir.");
        }
    }
}
