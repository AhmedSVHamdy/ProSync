using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Authentication.Authentication
{
    public class GoogleLoginRequestDto
    {
        public string IdToken { get; set; } = string.Empty;   
    }
}
