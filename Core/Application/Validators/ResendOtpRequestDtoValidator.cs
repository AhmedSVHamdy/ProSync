using Core.Application.DTO.Authentication;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Application.Validators
{
    public class ResendOtpRequestDtoValidator : AbstractValidator<ResendOtpRequestDto>
    {
        public ResendOtpRequestDtoValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("البريد الإلكتروني مطلوب.")
                .EmailAddress().WithMessage("صيغة البريد الإلكتروني غير صحيحة.");
        }
    }
}
