using ApiProjeKampi.WebApi.Entities;
using FluentValidation;

namespace ApiProjeKampi.WebApi.ValidationRules
{
    public class ReservationValidator : AbstractValidator<Reservation>
    {
        public ReservationValidator()
        {
            RuleFor(x => x.NameSurname)
                .NotEmpty().WithMessage("Ad soyad boş bırakılamaz.")
                .MinimumLength(3).WithMessage("Ad soyad en az 3 karakter olmalıdır.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("E-posta boş bırakılamaz.")
                .EmailAddress().WithMessage("Geçerli bir e-posta adresi giriniz.");

            RuleFor(x => x.Phone)
                .NotEmpty().WithMessage("Telefon numarası boş bırakılamaz.");


            RuleFor(x => x.ReservationTime)
                .NotEmpty().WithMessage("Rezervasyon saati boş bırakılamaz.");

            RuleFor(x => x.CountOfPeople)
                .GreaterThan(0).WithMessage("Kişi sayısı en az 1 olmalıdır.")
                .LessThanOrEqualTo(50).WithMessage("Kişi sayısı en fazla 50 olabilir.");

            RuleFor(x => x.Status)
                .NotEmpty().WithMessage("Rezervasyon durumu boş bırakılamaz.");
        }
    }
}
