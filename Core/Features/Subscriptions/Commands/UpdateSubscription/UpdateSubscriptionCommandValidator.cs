using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Subscriptions.Commands.UpdateSubscription
{
    public class UpdateSubscriptionCommandValidator : AbstractValidator<UpdateSubscriptionCommand>
    {
        public UpdateSubscriptionCommandValidator()
        {
            RuleFor(x => x.NewPlanTier).IsInEnum();
        }
    }
}
