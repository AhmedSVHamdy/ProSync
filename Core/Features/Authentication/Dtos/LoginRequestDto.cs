using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Authentication.Authentication
{
    public class LoginRequestDto
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
