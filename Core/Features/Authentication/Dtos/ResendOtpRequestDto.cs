using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Authentication.Dtos
{
    public class ResendOtpRequestDto
    {
        public string Email { get; set; } = string.Empty;
    }
}
