using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Application.DTO.Authentication
{
    public class ForgotPasswordRequestDto
    {
        public string Email { get; set; } = string.Empty;
    }
}
