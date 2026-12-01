using Application.Features.Authentication.Authentication;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Authentication.Validators
{
    public class GoogleLoginRequestDtoValidator : AbstractValidator<GoogleLoginRequestDto>
    {
        public GoogleLoginRequestDtoValidator()
        {
            RuleFor(x => x.IdToken)
                .NotEmpty().WithMessage("توكن جوجل مطلوب.");
        }
    }
}
