using companyZITS.Core.ModelDto;
using FluentValidation;

namespace companyZITS.EF.BusinessServices.Common.Validators;

public class ImageBase64DtoValidator : AbstractValidator<ImageBase64Dto>
{
    public ImageBase64DtoValidator()
    {
        RuleFor(x => x.Base64String)
            .NotEmpty()
            .WithErrorCode("ImageRequired")
            .WithMessage("Image is required.");
    }
}
