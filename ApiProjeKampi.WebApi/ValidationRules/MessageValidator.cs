using ApiProjeKampi.WebApi.Entities;
using FluentValidation;

namespace ApiProjeKampi.WebApi.ValidationRules
{
    public class MessageValidator : AbstractValidator<Message>
    {
        public MessageValidator()
        {
            RuleFor(x => x.NameSurname)
                .NotEmpty().WithMessage("Ad soyad boş bırakılamaz.")
                .MinimumLength(3).WithMessage("Ad soyad en az 3 karakter olmalıdır.");

            RuleFor(x => x.Subject)
                .NotEmpty().WithMessage("Konu boş bırakılamaz.")
                .MaximumLength(150).WithMessage("Konu en fazla 150 karakter olabilir.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("E-posta boş bırakılamaz.")
                .EmailAddress().WithMessage("Geçerli bir e-posta adresi giriniz.");

            RuleFor(x => x.MessageDetail)
                .NotEmpty().WithMessage("Mesaj içeriği boş bırakılamaz.")
                .MinimumLength(5).WithMessage("Mesaj en az 5 karakter olmalıdır.")
                .MaximumLength(2000).WithMessage("Mesaj en fazla 2000 karakter olabilir.");

        }
    }
}
