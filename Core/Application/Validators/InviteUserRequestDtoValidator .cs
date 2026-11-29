using Core.Application.DTO;
using Core.Domain.Enums;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Application.Validators
{
    public class InviteUserRequestDtoValidator : AbstractValidator<InviteUserRequestDto>
    {
        public InviteUserRequestDtoValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("البريد الإلكتروني مطلوب.")
                .EmailAddress().WithMessage("صيغة البريد الإلكتروني غير صحيحة.");

            RuleFor(x => x.Role)
                .IsInEnum().WithMessage("الدور المحدد غير صالح.")
                .NotEqual(UserRole.Owner).WithMessage("لا يمكن دعوة مستخدم بدور مالك الشركة.");

            RuleFor(x => x.Specialty)
            .MaximumLength(100).WithMessage("التخصص طويل جداً.");
        }
    }
}
