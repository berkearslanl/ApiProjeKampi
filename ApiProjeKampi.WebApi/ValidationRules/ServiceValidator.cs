using ApiProjeKampi.WebApi.Entities;
using FluentValidation;

namespace ApiProjeKampi.WebApi.ValidationRules
{
    public class ServiceValidator : AbstractValidator<Service>
    {
        public ServiceValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Hizmet başlığı boş bırakılamaz.")
                .MaximumLength(100).WithMessage("Hizmet başlığı en fazla 100 karakter olabilir.");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Hizmet açıklaması boş bırakılamaz.")
                .MinimumLength(5).WithMessage("Hizmet açıklaması en az 5 karakter olmalıdır.")
                .MaximumLength(1000).WithMessage("Hizmet açıklaması en fazla 1000 karakter olabilir.");

        }
    }
}
