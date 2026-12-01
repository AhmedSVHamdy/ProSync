using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Authentication.Authentication
{
    public class ResendOtpRequestDto
    {
        public string Email { get; set; } = string.Empty;
    }
}
