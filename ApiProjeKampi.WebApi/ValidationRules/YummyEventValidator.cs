using ApiProjeKampi.WebApi.Entities;
using FluentValidation;

namespace ApiProjeKampi.WebApi.ValidationRules
{
    public class YummyEventValidator : AbstractValidator<YummyEvent>
    {
        public YummyEventValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Etkinlik başlığı boş bırakılamaz.")
                .MaximumLength(100).WithMessage("Etkinlik başlığı en fazla 100 karakter olabilir.");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Etkinlik açıklaması boş bırakılamaz.")
                .MinimumLength(10).WithMessage("Etkinlik açıklaması en az 10 karakter olmalıdır.")
                .MaximumLength(500).WithMessage("Etkinlik açıklaması en fazla 500 karakter olabilir.");

            RuleFor(x => x.Price)
                .GreaterThanOrEqualTo(0).WithMessage("Fiyat 0'dan küçük olamaz.")
                .LessThanOrEqualTo(100000).WithMessage("Fiyat makul bir aralıkta olmalıdır.");

        }
    }
}
