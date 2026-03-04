using ApiProjeKampi.WebApi.Entities;
using FluentValidation;

namespace ApiProjeKampi.WebApi.ValidationRules
{
    public class FeatureValidator : AbstractValidator<Feature>
    {
        public FeatureValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Başlık boş bırakılamaz.")
                .MaximumLength(100).WithMessage("Başlık en fazla 100 karakter olabilir.");

            RuleFor(x => x.SubTitle)
                .NotEmpty().WithMessage("Alt başlık boş bırakılamaz.")
                .MaximumLength(150).WithMessage("Alt başlık en fazla 150 karakter olabilir.");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Açıklama boş bırakılamaz.")
                .MinimumLength(10).WithMessage("Açıklama en az 10 karakter olmalıdır.");

            RuleFor(x => x.VideoUrl)
                .NotEmpty().WithMessage("Video URL alanı boş bırakılamaz.")
                .Must(BeAValidUrl).WithMessage("Geçerli bir video URL giriniz.");

            RuleFor(x => x.ImageUrl)
                .NotEmpty().WithMessage("Resim URL alanı boş bırakılamaz.")
                .Must(BeAValidUrl).WithMessage("Geçerli bir resim URL giriniz.");
        }

        private bool BeAValidUrl(string url)
        {
            return Uri.TryCreate(url, UriKind.Absolute, out _);
        }
    }
}
