using ApiProjeKampi.WebApi.Entities;
using FluentValidation;

namespace ApiProjeKampi.WebApi.ValidationRules
{
    public class ContactValidator : AbstractValidator<Contact>
    {
        public ContactValidator()
        {
            RuleFor(x => x.MapLocation)
                .NotEmpty().WithMessage("Harita konumu boş bırakılamaz.");

            RuleFor(x => x.Adress)
                .NotEmpty().WithMessage("Adres boş bırakılamaz.")
                .MinimumLength(5).WithMessage("Adres en az 5 karakter olmalıdır.");

            RuleFor(x => x.Phone)
                .NotEmpty().WithMessage("Telefon numarası boş bırakılamaz.")
                .Matches(@"^\+?\d{10,15}$").WithMessage("Geçerli bir telefon numarası giriniz.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("E-posta boş bırakılamaz.")
                .EmailAddress().WithMessage("Geçerli bir e-posta adresi giriniz.");

            RuleFor(x => x.OpenHours)
                .NotEmpty().WithMessage("Çalışma saatleri boş bırakılamaz.");
        }
    }
}
